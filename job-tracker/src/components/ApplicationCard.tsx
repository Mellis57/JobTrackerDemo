import type { JobApplication } from "../types/JobApplication";

export function ApplicationCard(props: {
  app: JobApplication;
  onEdit: () => void;
  onDelete: () => void;
}) {
  const { app } = props;

  return (
    <div style={{ border: "1px solid #333", borderRadius: 10, padding: 12 }}>
      <div style={{ display: "flex", justifyContent: "space-between", gap: 12 }}>
        <div>
          <div style={{ fontSize: 18, fontWeight: 600 }}>{app.company}</div>
          <div style={{ opacity: 0.9 }}>{app.role}</div>
          <div style={{ opacity: 0.7, fontSize: 13 }}>
            {app.status} • Applied {app.appliedDate}
          </div>
          {app.url && (
            <div style={{ marginTop: 6 }}>
              <a href={app.url} target="_blank" rel="noreferrer">Job link</a>
            </div>
          )}
        </div>

        <div style={{ display: "flex", gap: 8, alignItems: "start" }}>
          <button onClick={props.onEdit}>Edit</button>
          <button onClick={props.onDelete}>Delete</button>
        </div>
      </div>

      {app.notes && <p style={{ marginTop: 10, opacity: 0.9 }}>{app.notes}</p>}
    </div>
  );
}