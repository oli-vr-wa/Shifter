export type JobListItem = {
    id: string;
    clientDisplayName: string;
    title: string;
    description: string;
    purchaseOrderNumber: string;
    priority: number;
    status: number;
    receivedDate: string | null;
    targetStartDate: string | null;
    deadline: string | null;
    completionDate: string | null;
    siteAddress: string;
}