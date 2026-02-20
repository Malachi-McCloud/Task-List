import { useState } from "react";
import { createTask } from "../api/tasks";

interface CreateTaskProps {
  onTaskCreated: () => void;
}

export default function CreateTask({ onTaskCreated }: CreateTaskProps) {
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    await createTask({ title, description });
    onTaskCreated();
    setTitle("");
    setDescription("");
  }

  return (
   <form
  onSubmit={handleSubmit}
  style={{
    marginBottom: "1rem",
    display: "flex",
    flexDirection: "column",
    gap: "0.75rem"   // ← this spaces out all inputs + button
  }}
>

      <input
        type="text"
        placeholder="Task title"
        value={title}
        onChange={e => setTitle(e.target.value)}
        required
      />
      <input
        type="text"
        placeholder="Description"
        value={description}
        onChange={e => setDescription(e.target.value)}
      />
      <button
  type="submit"
  style={{
    backgroundColor: "#4a6cf7",
    color: "white",
    border: "none",
    padding: "0.6rem 1rem",
    borderRadius: "6px",
    cursor: "pointer"
  }}
>
  Add Task
</button>

    </form>
  );
}
