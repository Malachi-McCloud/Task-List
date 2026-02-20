import { useEffect, useState } from "react";
import { getTasks } from "../api/tasks";
import type { TaskItem } from "../api/tasks";

import CreateTask from "./CreateTask";

export default function TaskList() {
  const [tasks, setTasks] = useState<TaskItem[]>([]);

  async function loadTasks() {
    const data = await getTasks();
    setTasks(data);
  }

  useEffect(() => {
    loadTasks();
  }, []);

  return (
    <div>
      <h2>Tasks</h2>

      <CreateTask onTaskCreated={loadTasks} />

      <ul>
        {tasks.map(t => (
          <li key={t.id}>
            <strong>{t.title}</strong> — {t.description}
          </li>
        ))}
      </ul>
    </div>
  );
}
