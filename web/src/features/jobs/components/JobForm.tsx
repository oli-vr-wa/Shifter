import { useForm } from "react-hook-form";
import { JobPriority, jobSchema, JobStatus, type JobRequest } from "../types/job.types";
import { zodResolver } from "@hookform/resolvers/zod";
import { useSavejob } from "../hooks/useSaveJob";
import { AddressSearch, Button, FormField, FormSelect } from "@/components";
import { jobPriorityTypeOptions, jobStatusTypeOptions } from "../constants/job-display";
import { useFormMutation } from "@/shared/hooks/useFormMutation";
import { currentDateForInput } from "@/lib/utils";

interface JobFormProps {
    initialData?: JobRequest | null;
    onSuccess: () => void;
    onCancel: () => void;
}

const defaultJobData: JobRequest = {
    title: '',
    description: '',
    purchaseOrderNumber: '',
    priority: JobPriority.Normal,
    status: JobStatus.Pending,
    siteAddress: null,
    receivedDate: currentDateForInput(),
    targetStartDate: null,
    deadline: null,
    clientId: null
}

export const JobForm = ({ initialData, onSuccess, onCancel }: JobFormProps) => {
    console.log('Initial data in JobForm:', initialData); 
    const isEditMode = !!initialData;
    const form = useForm<JobRequest>({
        resolver: zodResolver(jobSchema as any),
        defaultValues: initialData || defaultJobData,
    });
    const errors = form.formState.errors as Record<string, any>;

    const { mutate: saveJob, isPending } = useSavejob(isEditMode, onSuccess);

    const onSubmit = useFormMutation({
        form,
        mutate: saveJob,
        errorMessage: 'Unable to save job. Please try again.',
    });

    return (
        <div className="grow w-full bg-white p-6 rounded-xl border border-gray-100 shadow-sm">
            <div className="border-b border-gray-100 pb-4 mb-6">
                <h2 className="text-2xl font-bold text-gray-900">
                    {isEditMode ? 'Edit Job' : 'Add New Job'}
                </h2>
                <p className="mt-1 text-gray-600 text-sm">
                    {isEditMode ? 'Update the details for this job.' : 'Fill in the form below to add a new job.'}
                </p>
            </div>

            <form onSubmit={form.handleSubmit(onSubmit, (err) => console.log('Validation error', err))} className="flex flex-col space-y-4">
                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    <FormField
                        label="Title"
                        type="text"
                        placeholder="Enter job title"
                        error={errors.title?.message}
                        {...form.register('title')}
                    />

                    <FormField
                        label="Purchase Order Number"
                        type="text"
                        placeholder="Enter purchase order number"
                        error={errors.purchaseOrderNumber?.message}
                        {...form.register('purchaseOrderNumber')}
                    />
                </div>

                <FormField
                    label="Description"
                    type="textarea"
                    placeholder="Enter job description"
                    error={errors.description?.message}
                    {...form.register('description')}
                />                

                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    <FormSelect
                        label="Priority"
                        options={jobPriorityTypeOptions}
                        placeholder="Select job priority"
                        error={errors.priority?.message}
                        {...form.register('priority')}
                    />

                    <FormSelect
                        label="Status"
                        options={jobStatusTypeOptions}
                        placeholder="Select job status"
                        error={errors.status?.message}
                        {...form.register('status')}
                    />
                </div>

                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    <FormField
                        label="Received Date"
                        type="date"
                        placeholder="Select received date"
                        error={errors.receivedDate?.message}
                        {...form.register('receivedDate')}
                    />

                    <FormField
                        label="Target Start Date"
                        type="date"
                        placeholder="Select target start date"
                        error={errors.targetStartDate?.message}
                        {...form.register('targetStartDate')}
                    />
                </div>

                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                    <FormField
                        label="Deadline"
                        type="date"
                        placeholder="Select deadline"
                        error={errors.deadline?.message}
                        {...form.register('deadline')}
                    />

                    <FormField
                        label="Completion Date"
                        type="date"
                        placeholder="Select completion date"
                        error={errors.completionDate?.message}
                        {...form.register('completionDate')}
                    />
                </div>

                <div className="grid grid-cols-1 gap-4">
                    <AddressSearch
                        value={form.watch('siteAddress') ?? null}
                        onChange={(selectedAddress) => {
                            form.setValue('siteAddress', selectedAddress, { shouldValidate: true, shouldDirty: true });
                        }}
                        error={errors.siteAddress?.message}
                    />
                </div>

                {errors.root && <div className="text-red-500 text-sm">{errors.root.message}</div>}

                <div className="flex justify-end gap-3 pt-6 mt-6 border-t border-gray-100">
                    <Button type="button" onClick={onCancel} disabled={isPending} theme="secondary">
                        Cancel
                    </Button>
                    <Button type="submit" disabled={isPending}>
                        {isPending ? 'Saving...' : isEditMode ? 'Save Changes' : 'Add Job'}
                    </Button>
                </div>
            </form>
        </div>
    );
};