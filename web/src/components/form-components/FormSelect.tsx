import React from "react";
import { FormFieldError, Label, Select } from "@/components";

export interface FormSelectProps extends React.SelectHTMLAttributes<HTMLSelectElement> {
    label?: string;    
    options: { label: string; value: string; }[];
    placeholder?: string;
    error?: string | null;
}

export const FormSelect =  React.forwardRef<HTMLSelectElement, FormSelectProps>(({ label, options, placeholder, id, name, error, ...props }: FormSelectProps, ref) => {

    const inputId = id || name;
    const isInvalid = !!error;

    return (
        <div className="flex flex-col gap-1">
            {label && <Label htmlFor={inputId} display={label} />}
            <Select ref={ref} id={inputId} name={name} aria-invalid={isInvalid} {...props}>
                {placeholder && <option value="">{placeholder}</option>}
                {options.map((option) => (
                    <option key={option.value} value={option.value}>
                        {option.label}
                    </option>
                ))}
            </Select>
            {error && <FormFieldError error={error} />}
        </div>
    );
});