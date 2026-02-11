import { styles } from "../styles";

export default function DataRow({ item, onEdit, onDelete }) {
  return (
    <div style={styles.row}>
      <div style={styles.cellCode}>
        <b>{item.code}</b>
      </div>

      <div style={styles.cellDescription}>
        {item.description}
      </div>

      {item.leadTime !== undefined && (
        <div style={styles.cellLeadTime}>
          {item.leadTime}
        </div>
      )}

      <div style={styles.cellActions}>
        <button style={styles.button} onClick={() => onEdit(item)}>Edit</button>
        <button style={styles.button} onClick={() => onDelete(item.id)}>Delete</button>
      </div>
    </div>
  );
}
