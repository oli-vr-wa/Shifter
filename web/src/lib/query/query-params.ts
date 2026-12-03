type ParamValue = string | number | boolean;

/**
 * Converts an object of query parameters into a record suitable for use in a URL query string.
 * @param filter - An object containing query parameters.
 * @return A record of query parameters with string keys and values of type ParamValue.
 */
export const toQueryParams = (filter: object = {}): Record<string, ParamValue> => {
    const params: Record<string, ParamValue> = {};

    for (const [key, value] of Object.entries(filter)) {
        if (value === undefined || value === null) continue;

        if (typeof value === 'string') {
            const trimmed = value.trim();
            if (trimmed) params[key] = trimmed;
            continue;
        }

        params[key] = value as ParamValue;
    }

    return params;
}