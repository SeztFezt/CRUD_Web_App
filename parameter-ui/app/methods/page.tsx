"use client";

import { useEffect, useState } from "react";
import DataRow from "../components/DataRow";
import DataForm from "../components/DataForm";
import { styles } from "../styles";

export default function MethodsPage() {
  const [data, setData] = useState([]);
  const [code, setCode] = useState("");
  const [description, setDescription] = useState("");
  const [editingId, setEditingId] = useState(null);

  async function loadData() {
    const res = await fetch("http://localhost:5275/api/methods");
    const result = await res.json();
    setData(result);
  }

  async function addItem() {
    await fetch("http://localhost:5275/api/methods", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ code, description })
    });

    resetForm();
    loadData();
  }

  async function saveEdit() {
    await fetch(`http://localhost:5275/api/methods/${editingId}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ code, description })
    });

    resetForm();
    loadData();
  }

  async function deleteItem(id) {
    await fetch(`http://localhost:5275/api/methods/${id}`, {
      method: "DELETE"
    });

    loadData();
  }

  function startEdit(item) {
    setEditingId(item.id);
    setCode(item.code);
    setDescription(item.description);
  }

  function resetForm() {
    setEditingId(null);
    setCode("");
    setDescription("");
  }

  useEffect(() => {
    loadData();
  }, []);

  return (
    <div style={styles.page}>
      <h1 style={styles.title}>Methods</h1>

      <DataForm
        code={code}
        description={description}
        setCode={setCode}
        setDescription={setDescription}
        editingId={editingId}
        onSave={saveEdit}
        onAdd={addItem}
      />

      <div style={styles.list}>
        {data.map(item => (
          <DataRow
            key={item.id}
            item={item}
            onEdit={startEdit}
            onDelete={deleteItem}
          />
        ))}
      </div>
    </div>
  );
}
