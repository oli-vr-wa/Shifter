export const AutoGrid = ({ children }: { children: React.ReactNode }) => {
    return (
        <div className="grid grid-cols-1 md:grid-flow-col md:auto-cols-fr gap-4">
            {children}
        </div>
    );
};