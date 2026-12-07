import React from "react";
import { FormFieldError, Input, Label } from "@/components";

export interface FormFieldProps extends React.InputHTMLAttributes<HTMLInputElement> {
    label?: string;
    error?: string;
}

export const FormField = React.forwardRef<HTMLInputElement, FormFieldProps>(({ label, type = 'text', placeholder, error, id, name, ...props }, ref) => {

    const inputId = id || name;
    const isInvalid = !!error;

    return (
        <div className="flex flex-col">
            {label && <Label htmlFor={inputId} display={label} />}
            <Input ref={ref} id={inputId} name={name} type={type} placeholder={placeholder} aria-invalid={isInvalid} {...props} />
            {error && <FormFieldError error={error} />}
        </div>    
    );
});