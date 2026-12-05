import { useQuery } from "@tanstack/react-query";
import { useNavigate, useParams } from "react-router-dom";
import { jobsService } from "../../features/jobs/api/jobs.service";
import { JobPriority, JobStatus, type JobRequest } from "../../features/jobs/types/job.types";
import { JobForm } from "../../features/jobs/components/JobForm";

export default function EditJobPage() {
    const { jobId } = useParams<{ jobId: string }>();
    const navigate = useNavigate();

    const { data: jobData, isLoading, isError } = useQuery({
        queryKey: ["job", jobId],
        queryFn: async () => (await jobsService.getById(jobId!)).data,
        enabled: !!jobId,
    });

    if (isLoading) {
        return <div>Loading...</div>;
    }

    if (isError || !jobData) {
        return <div>Error loading job data.</div>;
    }

    const initialData: JobRequest = {
        id: jobData.id ?? '',
        clientId: jobData.clientId ?? '',
        title: jobData.title ?? '',
        description: jobData.description ?? '',
        purchaseOrderNumber: jobData.purchaseOrderNumber ?? '',
        priority: jobData.Priority ?? JobPriority.Normal,
        status: jobData.status ?? JobStatus.Pending,
        siteAddress: jobData.siteAddress ?? null,
        receivedDate: jobData.receivedDate ?? '',
        targetStartDate: jobData.targetStartDate ?? '',
        deadline: jobData.deadline ?? '',
        completionDate: jobData.completionDate ?? '',
    };

    return (
        <div className="w-full max-w">
            <JobForm
                initialData={initialData}
                onSuccess={() => navigate("/jobs")}
                onCancel={() => navigate("/jobs")}
            />
        </div>
    )
}