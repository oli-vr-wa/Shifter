interface FormFieldErrorProps {
    error: string;
}

export const FormFieldError: React.FC<FormFieldErrorProps> = ({ error }) => {
    return (
        <span className="mt-1 text-sm text-red-500">{error}</span>
    );
};