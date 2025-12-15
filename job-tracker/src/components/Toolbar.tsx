import type { ApplicationStatus } from "../types/JobApplication";

type Props = {
  searchText: string;
  onSearchTextChange: (v: string) => void;
  statusFilter: ApplicationStatus | "All";
  onStatusFilterChange: (v: ApplicationStatus | "All") => void;
  onNewClick: () => void;
};

export function Toolbar(props: Props) {
  return (
    <div style={{ display: "flex", gap: 12, alignItems: "center", margin: "12px 0" }}>
      <input
        value={props.searchText}
        onChange={(e) => props.onSearchTextChange(e.target.value)}
        placeholder="Search company or role…"
        style={{ flex: 1, padding: 8 }}
      />

      <select
        value={props.statusFilter}
        onChange={(e) => props.onStatusFilterChange(e.target.value as any)}
        style={{ padding: 8 }}
      >
        <option value="All">All</option>
        <option value="Applied">Applied</option>
        <option value="Interviewing">Interviewing</option>
        <option value="Offer">Offer</option>
        <option value="Rejected">Rejected</option>
      </select>

      <button onClick={props.onNewClick} style={{ padding: "8px 12px" }}>
        + New
      </button>
    </div>
  );
}
