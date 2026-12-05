import { useNavigate } from "react-router-dom";
import { JobForm } from "../../features/jobs/components/JobForm";

export default function NewJobPage() {
    const navigate = useNavigate();

    return (
        <div className="w-full max-w">
            <JobForm
                onSuccess={() => navigate('/jobs')}
                onCancel={() => navigate('/jobs')}
            />
        </div>
    )
}