export const ButtonsRow = ({ children }: { children: React.ReactNode }) => {
    return (
        <div className="flex justify-end gap-3 pt-6 mt-6 border-t border-gray-100">
            {children}
        </div>
    );
};