import type { FieldValues, Path } from "react-hook-form";
import { FormField, type FormFieldProps } from "./FormField";
import { useBoundField } from "@/shared/hooks/useBoundField";
import { humanize } from "@/lib/utils/humanize";

type BoundFieldProps<T extends FieldValues> = { name: Path<T> } & Omit<FormFieldProps, 'name' | 'error' | 'onChange' | 'onBlur'>;

/**
 * A wrapper around FormField that binds it to a specific field in a form using react-hook-form.
 * 
 * @param name - The name of the field to bind to, which should correspond to a key in the form's data structure.
 * @param label - The label to display for the field. If not provided, a humanized version of the field name will be used.
 * @param props - Additional props to pass to the FormField component, such as label, type, placeholder, etc.
 * @returns A FormField component that is bound to the specified field in the form, with validation and error handling integrated.
 */
export function BoundField<T extends FieldValues>({ name, label, ...props }: BoundFieldProps<T>) {
    return <FormField {...props} {...useBoundField<T>(name)} label={label ?? humanize(name)} />;
}