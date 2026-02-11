import { styles } from "../styles";

export default function DataForm({
  code,
  description,
  leadTime,
  setCode,
  setDescription,
  setLeadTime,
  editingId,
  onSave,
  onAdd
}) {
  return (
    <div style={{ marginBottom: 20 }}>
      <input
        style={styles.input}
        placeholder="Code"
        value={code}
        onChange={e => setCode(e.target.value)}
      />

      <input
        style={styles.input}
        placeholder="Description"
        value={description}
        onChange={e => setDescription(e.target.value)}
      />

      {setLeadTime && (
        <input
          style={styles.input}
          placeholder="Lead Time"
          value={leadTime}
          onChange={e => setLeadTime(e.target.value)}
        />
      )}

      {editingId ? (
        <button style={styles.button} onClick={onSave}>Save</button>
      ) : (
        <button style={styles.button} onClick={onAdd}>Add</button>
      )}
    </div>
  );
}
