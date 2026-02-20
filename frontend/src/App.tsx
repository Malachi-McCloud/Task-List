import TaskList from "./components/TaskList";

function App() {
  return (
    <div
      style={{
        display: "flex",
        justifyContent: "center",
        alignItems: "flex-start",
        width: "100%",              // ← REQUIRED
        minHeight: "100vh",
        paddingTop: "4rem",
        backgroundColor: "#e9eef5"

      }}
    >
      <div
        style={{
          width: "100%",
          maxWidth: "600px",
          background: "white",
          padding: "2rem",
          borderRadius: "8px",
          boxShadow: "0 4px 12px rgba(0,0,0,0.1)"
        }}
      >
        <h1 style={{ textAlign: "center" }}>Task Manager</h1>
        <TaskList />
      </div>
    </div>
  );
}

export default App;
