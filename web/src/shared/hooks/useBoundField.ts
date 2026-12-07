import { get, useFormContext, type FieldValues, type Path, type RegisterOptions } from "react-hook-form";

/**
 * A custom hook that binds a form field to the form context and returns the necessary props for the field component.
 * @param name - The name of the form field.
 * @param options - Optional registration options for the form field, such as validation rules.
 * @returns An object containing the props to be spread onto the form field component, including the `register` function and any validation errors.
 */
export function useBoundField<T extends FieldValues>(name: Path<T>, options?: RegisterOptions<T>) {
    const { register, formState: { errors } } = useFormContext<T>();
    return {
        ...register(name, options),
        error: get(errors, name)?.message as string | undefined,
    }
}