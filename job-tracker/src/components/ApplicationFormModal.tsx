import { useEffect, useState } from "react";
import type { ApplicationStatus, JobApplication } from "../types/JobApplication";

type CreateInput = Omit<JobApplication, "id">;

export function ApplicationFormModal(props: {
  isOpen: boolean;
  title: string;
  initialValue: JobApplication | null;
  onClose: () => void;
  onSave: (app: JobApplication | CreateInput) => void;
}) {
  const [company, setCompany] = useState("");
  const [role, setRole] = useState("");
  const [status, setStatus] = useState<ApplicationStatus>("Applied");
  const [appliedDate, setAppliedDate] = useState("");
  const [url, setUrl] = useState("");
  const [notes, setNotes] = useState("");

  useEffect(() => {
    if (!props.isOpen) return;

    const today = new Date().toISOString().slice(0, 10);

    if (props.initialValue) {
      const a = props.initialValue;
      setCompany(a.company);
      setRole(a.role);
      setStatus(a.status);
      setAppliedDate(a.appliedDate);
      setUrl(a.url ?? "");
      setNotes(a.notes ?? "");
    } else {
      setCompany("");
      setRole("");
      setStatus("Applied");
      setAppliedDate(today);
      setUrl("");
      setNotes("");
    }
  }, [props.isOpen, props.initialValue]);

  if (!props.isOpen) return null;

  const canSave = company.trim() && role.trim() && appliedDate;

  function save() {
    if (!canSave) return;

    if (props.initialValue) {
      props.onSave({
        ...props.initialValue,
        company: company.trim(),
        role: role.trim(),
        status,
        appliedDate,
        url: url.trim() || undefined,
        notes: notes.trim() || undefined,
      });
    } else {
      props.onSave({
        company: company.trim(),
        role: role.trim(),
        status,
        appliedDate,
        url: url.trim() || undefined,
        notes: notes.trim() || undefined,
      });
    }
  }

  return (
    <div style={{
      position: "fixed", inset: 0, background: "rgba(0,0,0,0.6)",
      display: "grid", placeItems: "center", padding: 16
    }}>
      <div style={{ width: "min(700px, 100%)", background: "#111", padding: 16, borderRadius: 12 }}>
        <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
          <h2 style={{ margin: 0 }}>{props.title}</h2>
          <button onClick={props.onClose}>X</button>
        </div>

        <div style={{ display: "grid", gap: 10, marginTop: 12 }}>
          <input value={company} onChange={e => setCompany(e.target.value)} placeholder="Company *" />
          <input value={role} onChange={e => setRole(e.target.value)} placeholder="Role *" />

          <div style={{ display: "flex", gap: 10 }}>
            <select value={status} onChange={e => setStatus(e.target.value as ApplicationStatus)} style={{ flex: 1 }}>
              <option value="Applied">Applied</option>
              <option value="Interviewing">Interviewing</option>
              <option value="Offer">Offer</option>
              <option value="Rejected">Rejected</option>
            </select>

            <input type="date" value={appliedDate} onChange={e => setAppliedDate(e.target.value)} style={{ flex: 1 }} />
          </div>

          <input value={url} onChange={e => setUrl(e.target.value)} placeholder="Job URL (optional)" />
          <textarea value={notes} onChange={e => setNotes(e.target.value)} placeholder="Notes (optional)" rows={4} />

          <div style={{ display: "flex", justifyContent: "end", gap: 10 }}>
            <button onClick={props.onClose}>Cancel</button>
            <button onClick={save} disabled={!canSave}>Save</button>
          </div>
        </div>
      </div>
    </div>
  );
}