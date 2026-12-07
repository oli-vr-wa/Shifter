import { useForm } from "react-hook-form";
import { JobPriority, jobSchema, JobStatus, type JobRequest } from "../types/job.types";
import { zodResolver } from "@hookform/resolvers/zod";
import { useSavejob } from "../hooks/useSaveJob";
import { AutoGrid, BoundAddressSearch, BoundField, BoundTextArea, BoundSelect, Button, ButtonsRow, Form, FormFieldError } from "@/components";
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

const JobField = BoundField<JobRequest>;
const JobTextArea = BoundTextArea<JobRequest>;
const JobSelect = BoundSelect<JobRequest>;
const JobAddressSearch = BoundAddressSearch<JobRequest>;

export const JobForm = ({ initialData, onSuccess, onCancel }: JobFormProps) => {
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
        <Form
            form={form}
            onSubmit={onSubmit}
            title={isEditMode ? 'Edit Job' : 'Add New Job'}
            description={isEditMode ? 'Update the details for this job.' : 'Fill in the form below to add a new job.'}>
        
            <AutoGrid>
                <JobField name="title" placeholder="Enter job title" />
                <JobField name="purchaseOrderNumber" placeholder="Enter purchase order number" />
            </AutoGrid>

            <JobTextArea name="description" placeholder="Enter job description" />                

            <AutoGrid>
                <JobSelect name="priority" placeholder="Select job priority" options={jobPriorityTypeOptions} />
                <JobSelect name="status" placeholder="Select job status" options={jobStatusTypeOptions} />
            </AutoGrid>

            <AutoGrid>  
                <JobField name="receivedDate" type="date" placeholder="Select received date" />
                <JobField name="targetStartDate" type="date" placeholder="Select target start date" />
            </AutoGrid>

            <AutoGrid>
                <JobField name="deadline" type="date" placeholder="Select deadline" />
                <JobField name="completionDate" type="date" placeholder="Select completion date" />
            </AutoGrid>
            
            <JobAddressSearch name="siteAddress" />
            
            {errors.root && <FormFieldError error={errors.root.message} />}

            <ButtonsRow>
                <Button type="button" onClick={onCancel} disabled={isPending} theme="secondary">Cancel</Button>
                <Button type="submit" disabled={isPending}>
                    {isPending ? 'Saving...' : isEditMode ? 'Save Changes' : 'Add Job'}
                </Button>
            </ButtonsRow>            
        </Form>
    );
};