import apiClient from "@/lib/client";
import type { JobRequest } from "../types/job.types";
import type { JobQueryFilter } from "../constants/job-display";

const urlBase = "/operations";

export const jobsService = {    
    getAll: async (filter: JobQueryFilter = {}) => await apiClient.get(`${urlBase}/jobs`, { params: filter }),
    getById: async (jobId: string) => await apiClient.get(`${urlBase}/jobs/${jobId}`),    
    getByClientId: async (clientId: string, filter: JobQueryFilter = {}) => await apiClient.get(`${urlBase}/clients/${clientId}/jobs`, { params: filter }),
    add: async (data: JobRequest) => await apiClient.post(`${urlBase}/jobs`, data),
    update: async (jobId: string, data: JobRequest) => await apiClient.patch(`${urlBase}/jobs/${jobId}`, data),
}