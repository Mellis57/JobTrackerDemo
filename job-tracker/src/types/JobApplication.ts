export type ApplicationStatus = "Applied" | "Interviewing" | "Offer" | "Rejected";

export interface JobApplication {
    id: string;
    company: string;
    role: string;
    status: ApplicationStatus;
    appliedDate: string; // ISO date: "2025-12-11"
    notes?: string;
    url?: string;
}