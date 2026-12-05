import { useNavigate } from "react-router-dom";
import { useListQuery } from "@/shared/hooks/useListQuery";
import type { JobListItem } from "../types/job-list-item.types";
import { jobsService } from "../api/jobs.service";
import { DataTable, type ColumnDef } from "@/components/ui/DataTable";
import { PencilSquareIcon } from "@heroicons/react/16/solid";
import { Badge } from "@/components/ui/Badge";
import { getJobStatusBadge, getJobStatusLabel, type JobQueryFilter } from "../constants/job-display";
import { toInputDate } from "../../../lib/utils";

export const JobsTable = ({ clientId }: { clientId?: string })   => {
    const navigate = useNavigate();
    
    const list = useListQuery<JobListItem, JobQueryFilter>(
        clientId ? `jobs-client-${clientId}` : "jobs",
        f => clientId ? jobsService.getByClientId(clientId, f) : jobsService.getAll(f),
    );

    const columns: ColumnDef<JobListItem>[] = [
        { header: 'JOB', cell: row => <span className="font-medium text-gray-900">{row.title}</span> },
        { header: 'ADDRESS', cell: row => <span className="text-sm text-gray-600">{row.siteAddress}</span> },
        { header: 'STATUS', cell: row => <Badge type={getJobStatusBadge(row.status)}>{getJobStatusLabel(row.status)}</Badge> },
        { header: 'PRIORITY', cell: row => <span className="text-sm text-gray-600">{row.priority}</span> },
        { header: 'TARGET START DATE', cell: row => <span className="text-sm text-gray-600">{toInputDate(row.targetStartDate)}</span> },
        { header: 'DEADLINE', cell: row => <span className="text-sm text-gray-600">{toInputDate(row.deadline)}</span> },
        {
            header: 'ACTIONS',
            className: 'text-right',
            cell: row => (
                <div className="flex justify-end">
                    <button onClick={() => navigate(`/jobs/${row.id}/edit`)} className="text-gray-400 hover:text-teal-600 cursor-pointer" aria-label={`Edit ${row.title}`}>
                        <PencilSquareIcon className="w-5 h-5" />
                    </button>
                </div>
            ),
        },
    ]

    return (
        <DataTable
            columns={columns}
            data={list.items}
            isLoading={list.isLoading}
            isLoadError={list.isError}
            showToolbar
            searchTerm={list.searchTerm}
            onSearchChange={list.setSearchTerm}
            searchPlaceholder="Search job..."
            showFilters
        />
    );
}