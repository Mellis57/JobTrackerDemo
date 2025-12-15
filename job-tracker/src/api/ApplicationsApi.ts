import type { JobApplication } from "../types/JobApplication";

const baseUrl = "/api/job-applications"; 

async function handle<T>(res: Response): Promise<T> {
  if (!res.ok) {
    const text = await res.text().catch(() => "");
    throw new Error(text || `Request failed: ${res.status}`);
  }
  return res.json() as Promise<T>;
}

export const applicationsApi = {
  getAll: async (): Promise<JobApplication[]> => {
    const res = await fetch(baseUrl);
    return handle<JobApplication[]>(res);
  },

  getById: async (id: string): Promise<JobApplication> => {
    const res = await fetch(`${baseUrl}/${id}`);
    return handle<JobApplication>(res);
  },

  create: async (input: Omit<JobApplication, "id">): Promise<JobApplication> => {
    const res = await fetch(baseUrl, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(input),
    });
    return handle<JobApplication>(res);
  },

  update: async (app: JobApplication): Promise<JobApplication> => {
    const res = await fetch(`${baseUrl}/${app.id}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(app),
    });
    return handle<JobApplication>(res);
  },

  remove: async (id: string): Promise<void> => {
    const res = await fetch(`${baseUrl}/${id}`, { method: "DELETE" });
    if (!res.ok) throw new Error(`Delete failed: ${res.status}`);
  },
};