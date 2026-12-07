import { useMutation, useQueryClient } from "@tanstack/react-query";
import type { JobRequest } from "../types/job.types";
import { jobsService } from "../api/jobs.service";
import { toNull } from "@/lib/utils";

const toPayload = (data: JobRequest): JobRequest => ({
    ...data,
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
            return isEditMode && payload.id ? jobsService.update(payload.id, payload) : jobsService.add(payload);
        },
        onSuccess: (_result, variables) => {
            queryClient.invalidateQueries({ queryKey: ['jobs'] });
            if (variables.id) queryClient.invalidateQueries({ queryKey: ["job", variables.id] });
            onSuccess();
        }
    });
}