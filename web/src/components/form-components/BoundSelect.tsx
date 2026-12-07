import type { FieldValues, Path } from "react-hook-form";
import { FormSelect, type FormSelectProps } from "./FormSelect";
import { useBoundField } from "@/shared/hooks/useBoundField";
import { humanize } from "@/lib/utils/humanize";

type BoundSelectProps<T extends FieldValues> = { name: Path<T> } & Omit<FormSelectProps, 'name' | 'error' | 'onChange' | 'onBlur'>;

/**
 * A wrapper around FormSelect that binds it to a specific field in a form using react-hook-form.
 * 
 * @param name - The name of the field to bind to, which should correspond to a key in the form's data structure.
 * @param label - The label to display for the select field. If not provided, a humanized version of the field name will be used.
 * @param props - Additional props to pass to the FormSelect component, such as label, options, placeholder, etc.
 * @returns A FormSelect component that is bound to the specified field in the form, with validation and error handling integrated.
 */
export function BoundSelect<T extends FieldValues>({ name, label, ...props }: BoundSelectProps<T>) {
    return <FormSelect {...props} {...useBoundField<T>(name)} label={label ?? humanize(name)} />;
}