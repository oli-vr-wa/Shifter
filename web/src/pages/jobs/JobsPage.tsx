import { useNavigate } from "react-router-dom";
import { PlusIcon } from "@heroicons/react/16/solid";
import { Button } from "@/components";
import { JobsTable } from "@/features/jobs/components/JobsTable";

export default function JobsPage() {
    const navigate = useNavigate();

    return (
        <div className="w-full max-w">
            <div className="flex justify-between items-start mb-8">
                <div>
                    <h1 className="text-2xl font-bold text-gray-900 mb-1">Jobs</h1>
                    <p className="text-gray-500 text-sm">Manage jobs, job details, and active jobs.</p>
                </div>

                <Button
                    className="flex items-center gap-2"
                    onClick={() => navigate('/jobs/new')}
                >
                    <PlusIcon className="w-5 h-5" />
                    Add Job
                </Button>
            </div>

            <JobsTable />
        </div>
    )
}