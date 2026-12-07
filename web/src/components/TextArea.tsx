import React from "react";
import { cn } from "@/lib/utils";

const TextArea = React.forwardRef<HTMLTextAreaElement, React.TextareaHTMLAttributes<HTMLTextAreaElement>>(
    ({ className, rows = 3, ...props }, ref) => {

        return (
            <textarea
                ref={ref}
                cols={30}
                rows={rows}
                className={cn(
                    "rounded-md border border-gray-300 p-2 " +
                    "focus:border-teal-500 focus:outline-hidden focus:ring-1 focus:ring-teal-500 " +
                    "disabled:bg-gray-100 disabled:text-gray-500 disabled:cursor-not-allowed " +
                    "aria-invalid:border-red-500 aria-invalid:focus:border-red-500 aria-invalid:focus:ring-red-500",
                    className
                )}
                autoComplete="off"
                {...props}
            />
        );
    }
);

export default TextArea;