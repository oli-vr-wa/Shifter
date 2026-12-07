/**
 * Converts a dot-separated path string into a human-readable format.
 * For example, "order.purchaseOrderNumber" becomes "Purchase Order Number".
 * 
 * @param path - The dot-separated path string to humanize.
 * @return A human-readable string representation of the last segment of the path.
 */
export const humanize = (path: string): string => {
    const last = path.split('.').pop() ?? path;     // Get the last part of the path after the last dot
    return last
        .replace(/([a-z0-9])([A-Z])/g, '$1 $2')     // Add space before capital letters
        .replace(/^./, c => c.toUpperCase())        // Capitalize the first letter
}