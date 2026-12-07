import { useController, type FieldValues, type Path } from "react-hook-form";
import { AddressSearch, type AddressSearchProps } from "../ui/address-search/AddressSearch";
import { humanize } from "@/lib/utils/humanize";

type BoundAddressSearchProps<T extends FieldValues> = { name: Path<T> } & Omit<AddressSearchProps, 'value' | 'error' | 'onChange'>;

/**
 * A wrapper around AddressSearch that binds it to a specific field in a form using react-hook-form.
 * 
 * @param name - The name of the field to bind to, which should correspond to a key in the form's data structure.
 * @param label - The label to display for the address search field. If not provided, a humanized version of the field name will be used.
 * @param props - Additional props to pass to the AddressSearch component, such as label, placeholder, etc.
 * @returns An AddressSearch component that is bound to the specified field in the form, with validation and error handling integrated.
 */
export function BoundAddressSearch<T extends FieldValues>({ name, label, ...props }: BoundAddressSearchProps<T>) {
    const { field, fieldState } = useController<T>({ name });

    return (
        <AddressSearch
            {...props}
            label={label ?? humanize(name)}
            value={field.value ?? null}
            onChange={field.onChange}
            error={fieldState.error?.message}
        />
    );
};