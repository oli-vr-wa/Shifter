import { useMutation, useQueryClient } from "@tanstack/react-query";
import type { JobRequest } from "../types/job.types";
import { jobsService } from "../api/jobs.service";
import { toNull } from "@/lib/utils";

const toPayload = (data: JobRequest): JobRequest => ({
    ...data,
    priority: Number(data.priority),
    status: Number(data.status),
    completionDate: toNull(data.completionDate),
    deadline: toNull(data.deadline),
    receivedDate: toNull(data.receivedDate),
    targetStartDate: toNull(data.targetStartDate),
});

export const useSavejob = (isEditMode: boolean, onSuccess: () => void) => {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: (data: JobRequest) => {
            const payload = toPayload(data);
            return isEditMode && data.id ? jobsService.update(data.id, payload) : jobsService.add(payload);
        },
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['jobs'] });
            onSuccess();
        }
    });
}