import type { BaseQueryFilter } from "@/shared/types";
import { JobPriority, JobStatus } from "../types/job.types";
import type { BadgeType } from "@/components/ui/Badge";

export type JobQueryFilter = BaseQueryFilter & {
    clientId?: string | null;
    status?: number | null;
    priority?: number | null;
}

// Job Status Display Mapping
export type JobStatusValue = (typeof JobStatus)[keyof typeof JobStatus];

export const JobStatusLabels: Record<JobStatusValue, string> = {
    [JobStatus.Pending]: 'Pending',
    [JobStatus.Scheduled]: 'Scheduled',
    [JobStatus.InProgress]: 'In Progress',
    [JobStatus.OnHold]: 'On Hold',
    [JobStatus.Completed]: 'Completed',
    [JobStatus.Cancelled]: 'Cancelled',
};

export const jobStatusBadge: Record<JobStatusValue, BadgeType> = {
    [JobStatus.Pending]: 'default',
    [JobStatus.Scheduled]: 'default',
    [JobStatus.InProgress]: 'info',
    [JobStatus.OnHold]: 'warning',
    [JobStatus.Completed]: 'success',
    [JobStatus.Cancelled]: 'error',
}

/**
 * Returns the display label for a given job status value.
 * @param status - The job status value (number or JobStatusValue).
 * @returns The corresponding display label for the job status, or 'Unknown' if the status is not recognized.
 */
export function getJobStatusLabel(status: JobStatusValue | number): string {
    return JobStatusLabels[status as JobStatusValue] ?? 'Unknown';
}

/**
 * Returns the badge type for a given job status value.
 * @param status - The job status value (number or JobStatusValue).
 * @returns The corresponding badge type for the job status, or 'default' if the status is not recognized.
 */
export function getJobStatusBadge(status: JobStatusValue | number): BadgeType {
    return jobStatusBadge[status as JobStatusValue] ?? 'default';
}

export const jobPriorityTypeOptions = [
    { label: 'Low', value: String(JobPriority.Low) },
    { label: 'Normal', value: String(JobPriority.Normal) },
    { label: 'High', value: String(JobPriority.High) },
    { label: 'Urgent', value: String(JobPriority.Urgent) },
];

export const jobStatusTypeOptions = [
    { label: 'Pending', value: String(JobStatus.Pending) },
    { label: 'Scheduled', value: String(JobStatus.Scheduled) },
    { label: 'In Progress', value: String(JobStatus.InProgress) },
    { label: 'On Hold', value: String(JobStatus.OnHold) },
    { label: 'Completed', value: String(JobStatus.Completed) },
    { label: 'Cancelled', value: String(JobStatus.Cancelled) },
];