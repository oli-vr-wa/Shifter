import type { FieldValues, Path } from "react-hook-form";
import { FormTextArea, type FormTextAreaProps } from "./FormTextArea";
import { useBoundField } from "@/shared/hooks/useBoundField";
import { humanize } from "@/lib/utils/humanize";

type BoundTextAreaProps<T extends FieldValues> = { name: Path<T> } & Omit<FormTextAreaProps, 'name' | 'error' | 'onChange' | 'onBlur'>;

/**
 * A wrapper around FormTextArea that binds it to a specific field in a form using react-hook-form.
 * 
 * @param name - The name of the field to bind to, which should correspond to a key in the form's data structure.
 * @param label - The label to display for the text area field. If not provided, a humanized version of the field name will be used.
 * @param props - Additional props to pass to the FormTextArea component, such as label, placeholder, rows, etc.
 * @returns A FormTextArea component that is bound to the specified field in the form, with validation and error handling integrated.
 */
export function BoundTextArea<T extends FieldValues>({ name, label, ...props }: BoundTextAreaProps<T>) {
    return <FormTextArea {...props} {...useBoundField<T>(name)} label={label ?? humanize(name)} />;
}