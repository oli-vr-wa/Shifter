import React from "react";

interface LabelProps extends React.LabelHTMLAttributes<HTMLLabelElement> {
    display: string;
}

export const Label = React.forwardRef<HTMLLabelElement, LabelProps>(({ htmlFor, display, ...props }) => {
    return (
        <label htmlFor={htmlFor} className="mb-1 text-sm font-medium text-gray-700" {...props}>{display}</label>
    );
});

export default Label;