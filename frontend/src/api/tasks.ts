const API_URL = "http://localhost:5056";

// Bridges our frontend to the backend

export interface TaskItem {
    id: string;
    title: string;
    description?: string;
    isComplete: boolean;
    createdAt: string;
}

export async function getTasks(): Promise<TaskItem[]> {
    const res = await fetch(`${API_URL}/tasks`);
    return res.json();
} 

export async function createTask(task: {
    title: string;
    description?: string;
}): Promise<TaskItem> {
    const res = await fetch(`${API_URL}/tasks`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(task)
    });
    return res.json();
}