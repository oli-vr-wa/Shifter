import { useMutation, useQueryClient } from "@tanstack/react-query";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { employeeService } from "../api/employee.service";
import { AutoGrid, BoundField, BoundSelect, Button, ButtonsRow, Form, FormFieldError } from "@/components";
import { employeeRequestSchema, UserRole, type EmployeeRequest } from "../types";
import { useFormMutation } from "@/shared/hooks/useFormMutation";

interface EmployeeFormProps {
    initialData?: EmployeeRequest | null,
    onSuccess: () => void;
    onCancel: () => void;
}

const roleOptions = [
    { label: "Company Owner", value: UserRole.CompanyOwner.toString() },
    { label: "Admin", value: UserRole.Admin.toString() },
    { label: "Employee", value: UserRole.Employee.toString() },
];

const EmployeeField = BoundField<EmployeeRequest>;
const EmployeeSelect = BoundSelect<EmployeeRequest>;

export const EmployeeForm = ({ initialData, onSuccess, onCancel }: EmployeeFormProps) => {
    const queryClient = useQueryClient();
    const isEditMode = !!initialData;

    const defaultFormData: EmployeeRequest = initialData || {
        firstName: '',
        lastName: '',
        email: '',
        phoneNumber: '',
        jobPosition: '',
        employmentStartDate: '',
        role: UserRole.Employee,
    };
    
    const form = useForm<EmployeeRequest>({
        resolver: zodResolver(employeeRequestSchema as any),
        defaultValues: initialData || defaultFormData,
    });
    const errors = form.formState.errors as Record<string, any>;

    const { mutate: saveEmployee, isPending } = useMutation({
        mutationFn: (data: EmployeeRequest) => 
            isEditMode && data.id
                ? employeeService.update(data.id, data)
                : employeeService.create(data)
        ,
        onSuccess: (_result, variables) => {
            queryClient.invalidateQueries({ queryKey: ["employees"] });
            if (variables.id) queryClient.invalidateQueries({ queryKey: ["employee", variables.id] });
            onSuccess();
        }
    });

    const onSubmit = useFormMutation({
        form,
        mutate: saveEmployee,
        errorMessage: 'Unable to save employee. Please try again.',
    });

    return (
        <Form
            form={form}
            onSubmit={onSubmit}
            title={isEditMode ? 'Edit Employee' : 'Add New Employee'}
            description={isEditMode ? 'Update the details for this employee.' : 'Fill in the form below to add a new employee.'}
        >
            <AutoGrid>
                <EmployeeField name="firstName" placeholder="Enter first name" />
                <EmployeeField name="lastName" placeholder="Enter last name" />
            </AutoGrid>
                
            <AutoGrid>
                <EmployeeField name="email" type="email" placeholder="Enter email" />
                <EmployeeField name="phoneNumber" type="tel" placeholder="Enter phone number" />
            </AutoGrid>

            <AutoGrid>
                <EmployeeField name="jobPosition" placeholder="Enter position" />
                <EmployeeSelect name="role" placeholder="Select a role..." options={roleOptions} />
            </AutoGrid>               

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <EmployeeField name="employmentStartDate" type="date" placeholder="Select start date" />
            </div>

            {/* Display any error messages from the error prop state */}
            {errors.root && <FormFieldError error={errors.root.message} />}

            <ButtonsRow>
                <Button type="button" onClick={onCancel} disabled={isPending} theme="secondary">
                    Cancel
                </Button>
                <Button type="submit" disabled={isPending}>
                    {isPending ? 'Saving...' : (isEditMode ? 'Save Changes' : 'Add Employee')}
                </Button>
            </ButtonsRow>
        </Form>
    );
};

