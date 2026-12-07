import { z } from "zod";

export const UserRole = {
    CompanyOwner: 0,
    Admin: 1,
    Employee: 2
} as const;

export const employeeRequestSchema = z.object({
    id: z.uuid().optional(),
    firstName: z.string().min(1, "First name is required"),
    lastName: z.string().min(1, "Last name is required"),
    email: z.email("Invalid email address").min(1, "Email is required"),
    phoneNumber: z.string().min(1, "Phone number is required"),
    jobPosition: z.string().min(1, "Position is required"),
    employmentStartDate: z.string().min(1, "Employment start date is required"),
    role: z.coerce.number().pipe(z.enum(UserRole))
});

export type EmployeeRequest = z.infer<typeof employeeRequestSchema>;