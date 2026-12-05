import { z } from "zod";
import { addressSchema } from "@/shared/types";

export const JobPriority = {
    Low: 0,
    Normal: 1,
    High: 2,
    Urgent: 3
} as const;

export const JobStatus = {
    Pending: 0,
    Scheduled: 1,
    InProgress: 2,
    OnHold: 3,
    Completed: 4,
    Cancelled: 5
} as const;

export const jobSchema = z.object({
    id: z.uuid().optional(),
    clientId: z.uuid().nullish(),
    title: z.string().min(1, "Title is required"),
    description: z.string().nullish(),
    purchaseOrderNumber: z.string().nullish(),
    priority: z.coerce.number().pipe(z.enum(JobPriority)),
    status: z.coerce.number().pipe(z.enum(JobStatus)),
    receivedDate: z.string().nullish(),
    targetStartDate: z.string().nullish(),
    deadline: z.string().nullish(),
    completionDate: z.string().nullish(),
    siteAddress: addressSchema.nullish()
});

export type JobRequest = z.infer<typeof jobSchema>;