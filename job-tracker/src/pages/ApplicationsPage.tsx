import { useEffect, useMemo, useState } from "react";
import type { ApplicationStatus, JobApplication } from "../types/JobApplication";
import { applicationsApi } from "../api/ApplicationsApi";
import { Toolbar } from "../components/Toolbar";
import { ApplicationCard } from "../components/ApplicationCard";
import { ApplicationFormModal } from "../components/ApplicationFormModal";

const ALL = "All" as const;

export function ApplicationsPage() {
  const [apps, setApps] = useState<JobApplication[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [searchText, setSearchText] = useState("");
  const [statusFilter, setStatusFilter] = useState<ApplicationStatus | typeof ALL>(ALL);

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editing, setEditing] = useState<JobApplication | null>(null);

  useEffect(() => {
    (async () => {
      try {
        setLoading(true);
        setError(null);
        const data = await applicationsApi.getAll();
        setApps(data);
      } catch (e) {
        setError(e instanceof Error ? e.message : "Failed to load applications");
      } finally {
        setLoading(false);
      }
    })();
  }, []);

  const filtered = useMemo(() => {
    const q = searchText.trim().toLowerCase();

    return apps
      .filter(a => (statusFilter === ALL ? true : a.status === statusFilter))
      .filter(a => (q ? (a.company + " " + a.role).toLowerCase().includes(q) : true))
      .sort((a, b) => (a.appliedDate < b.appliedDate ? 1 : -1)); // newest first
  }, [apps, searchText, statusFilter]);

  function openNew() {
    setEditing(null);
    setIsModalOpen(true);
  }

  function openEdit(app: JobApplication) {
    setEditing(app);
    setIsModalOpen(true);
  }

  async function onSave(app: JobApplication | Omit<JobApplication, "id">) {
    try {
      setError(null);

      if ("id" in app) {
        const updated = await applicationsApi.update(app);
        setApps(prev => prev.map(p => (p.id === updated.id ? updated : p)));
      } else {
        const created = await applicationsApi.create(app);
        setApps(prev => [created, ...prev]);
      }

      setIsModalOpen(false);
      setEditing(null);
    } catch (e) {
      setError(e instanceof Error ? e.message : "Save failed");
    }
  }

  async function onDelete(id: string) {
    try {
      setError(null);
      await applicationsApi.remove(id);
      setApps(prev => prev.filter(p => p.id !== id));
    } catch (e) {
      setError(e instanceof Error ? e.message : "Delete failed");
    }
  }

  return (
    <div style={{ maxWidth: 900, margin: "0 auto", padding: 16 }}>
      <h1>Job Application Tracker</h1>

      <Toolbar
        searchText={searchText}
        onSearchTextChange={setSearchText}
        statusFilter={statusFilter}
        onStatusFilterChange={setStatusFilter}
        onNewClick={openNew}
      />

      {loading && <p>Loading…</p>}
      {error && <p style={{ color: "tomato" }}>{error}</p>}

      {!loading && filtered.length === 0 && <p>No applications found.</p>}

      <div style={{ display: "grid", gap: 12 }}>
        {filtered.map(app => (
          <ApplicationCard
            key={app.id}
            app={app}
            onEdit={() => openEdit(app)}
            onDelete={() => onDelete(app.id)}
          />
        ))}
      </div>

      <ApplicationFormModal
        isOpen={isModalOpen}
        title={editing ? "Edit application" : "New application"}
        initialValue={editing}
        onClose={() => {
          setIsModalOpen(false);
          setEditing(null);
        }}
        onSave={onSave}
      />
    </div>
  );
}
