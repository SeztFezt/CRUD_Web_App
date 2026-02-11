import Link from "next/link";

export default function Home() {
  const tables = [
    { name: "Parameter", path: "/parameters" },
    { name: "Analyses", path: "/analyses" },
    { name: "Methods", path: "/methods" },
    { name: "Sample Types", path: "/sampletypes" }
  ];

  return (
    <div style={styles.page}>
      <div style={styles.container}>
        <h1 style={styles.title}>Select Table</h1>

        <div style={styles.menu}>
          {tables.map((table) => (
            <Link key={table.path} href={table.path} style={styles.button}>
              {table.name}
            </Link>
          ))}
        </div>
      </div>
    </div>
  );
}

const styles = {
  page: {
    height: "100vh",
    backgroundColor: "#d3d3d3", // ✅ Gray background
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
  },

  container: {
    backgroundColor: "white",
    width: "700px",
    padding: "60px 40px",
    borderRadius: "40px", // ✅ Big rounded corners
    textAlign: "center",
  },

  title: {
    fontSize: "48px",
    color: "black",
    fontWeight: "bold",
    marginBottom: "50px",
  },

  menu: {
    display: "flex",
    flexDirection: "column",
    gap: "25px",
    alignItems: "center",
  },

  button: {
    display: "block",
    width: "260px",
    padding: "14px",
    backgroundColor: "#37a844", // ✅ Green
    color: "white",
    fontSize: "20px",
    fontWeight: "bold",
    textDecoration: "none",
    borderRadius: "20px", // ✅ Rounded buttons
    textAlign: "center",
  },
};
