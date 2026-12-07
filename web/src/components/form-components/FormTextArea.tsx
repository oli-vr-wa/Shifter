import React from "react";
import { TextArea, Label, FormFieldError } from "@/components";

export interface FormTextAreaProps extends React.TextareaHTMLAttributes<HTMLTextAreaElement> {
    label?: string;
    error?: string;
    rows?: number;
}

export const FormTextArea = React.forwardRef<HTMLTextAreaElement, FormTextAreaProps>(({ label, error, placeholder, rows = 3, id, name, ...props }, ref) => {

    const inputId = id || name;
    const isInvalid = !!error;

    return (
        <div className="flex flex-col">
            {label && <Label htmlFor={inputId} display={label} />}
            <TextArea ref={ref} id={inputId} name={name} placeholder={placeholder} rows={rows} aria-invalid={isInvalid} {...props} />
            {error && <FormFieldError error={error} />}
        </div>
    )
});