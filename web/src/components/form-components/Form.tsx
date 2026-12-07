import { FormProvider, type FieldValues, type SubmitHandler, type UseFormReturn } from "react-hook-form";

interface FormProps<T extends FieldValues> {
    form: UseFormReturn<T>;
    onSubmit: SubmitHandler<T>;
    children: React.ReactNode;    
    title?: string;
    description?: string;
}

export function Form<T extends FieldValues>({ form, onSubmit, children, title, description }: FormProps<T>) {
    return (
        <FormProvider {...form}>
            <div className="grow w-full bg-white p-6 rounded-xl border border-gray-100 shadow-sm">
                <div className="border-b border-gray-100 pb-4 mb-6">
                    {title && (<h2 className="text-2xl font-bold text-gray-900">{title}</h2>)}
                    {description && (<p className="mt-1 text-gray-600 text-sm">{description}</p>)}
                </div>
                <form onSubmit={form.handleSubmit(onSubmit)} className="flex flex-col space-y-4" noValidate>
                    {children}
                </form>
            </div>
        </FormProvider>
    );
}