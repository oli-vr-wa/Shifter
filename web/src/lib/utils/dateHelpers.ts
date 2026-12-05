/**
 * Formats a .NET ISO date string for an HTML <input type="date" />
 * Example: "2026-10-17T14:30:00Z" -> "2026-10-17"
 * @param isoString The ISO date string to format
 * @returns A formatted date string for input formatted as "YYYY-MM-DD"
 */
export const toInputDate = (isoString?: string | null): string => {
    if (!isoString) return '';
    return isoString.split('T')[0];
};

/**
 * Formats a .NET ISO date string for an HTML <input type="datetime-local" />
 * Example: "2026-10-17T14:30:00.123Z" -> "2026-10-17T14:30"
 * @param isoString The ISO date string to format
 * @returns A formatted date string for input formatted as "YYYY-MM-DDTHH:mm"
 */
export const toInputDateTime = (isoString?: string | null): string => {
    if (!isoString) return '';
    // Grabs exactly "YYYY-MM-DDTHH:mm" by slicing the first 16 characters
    return isoString.substring(0, 16);
};

/**
 * Gets the current date formatted for an HTML <input type="date" />
 * @returns A formatted date string for input formatted as "YYYY-MM-DD"
 */
export const currentDateForInput = (): string => {
    const now = new Date();
    return now.toISOString().substring(0, 10); // "YYYY-MM-DD"
}

/**
 * Gets the current date and time formatted for an HTML <input type="datetime-local" />
 * @returns A formatted date string for input formatted as "YYYY-MM-DDTHH:mm"
 */
export const currentDateTimeForInput = (): string => {
    const now = new Date();
    return now.toISOString().substring(0, 16); // "YYYY-MM-DDTHH:mm"
}

/**
 * Formats a .NET ISO date string for display in the UI
 * Example: "2026-10-17T14:30:00Z" -> "17 October 2026"
 * @param isoString The ISO date string to format
 * @returns A formatted date string for display formatted as "DD Month YYYY"
 */
export const toDisplayDate = (isoString?: string | null): string => {
    if (!isoString) return '';

    const date = new Date(isoString);
    return date.toLocaleDateString('en-AU', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
    });
}

/**
 * Formats a .NET ISO date string for display in the UI with time
 * Example: "2026-10-17T14:30:00Z" -> "17 October 2026, 2:30 PM"
 * @param isoString The ISO date string to format
 * @returns A formatted date string for display formatted as "DD Month YYYY, h:mm AM/PM"
 */
export const toDisplayDateTime = (isoString?: string | null): string => {
    if (!isoString) return '';

    const date = new Date(isoString);
    return date.toLocaleString('en-AU', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        hour: 'numeric',
        minute: 'numeric',
        hour12: true,
    });
}