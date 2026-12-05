import type { UseMutateFunction } from "@tanstack/react-query";
import type { UseFormReturn, FieldValues } from "react-hook-form";

interface UseFormMutationOptions<TFormValues extends FieldValues, TData, TError> {
    form: UseFormReturn<TFormValues>;
    mutate: UseMutateFunction<TData, TError, TFormValues, unknown>;
    errorMessage?: string | ((error: TError) => string);
}

/**
 * A custom hook that integrates react-hook-form with react-query's useMutation.
 * @template TFormValues - The type of the form values.
 * @template TData - The type of the data returned by the mutation.
 * @template TError - The type of the error returned by the mutation.
 * @param options - An object containing the form instance, mutation function, and an optional error message or function to generate an error message.
 * @returns A function that handles form submission, clears any existing errors, and invokes the mutation with the provided data. If an error occurs during 
 * the mutation, it sets a root-level error on the form with the specified error message.
 */
export function useFormMutation<TFormValues extends FieldValues, TData = unknown, TError = unknown>({
    form,
    mutate,
    errorMessage = 'Something went wrong. Please try again.',
}: UseFormMutationOptions<TFormValues, TData, TError>) {
    const handleFormSubmit = (data: TFormValues) => {
        form.clearErrors('root');

        mutate(data, {
            onError: (error) => {
                const message = typeof errorMessage === 'function' ? errorMessage(error) : errorMessage;
                form.setError('root', { type: 'server', message });
            }
        })
    }
    return handleFormSubmit;
}