import { isAxiosError } from 'axios';

export type LoginErrorCode =
    | 'invalid_credentials'
    | 'email_not_confirmed'
    | 'locked_out'
    | 'network'
    | 'server'
    | 'unknown';

const messages: Record<LoginErrorCode, string> = {
    invalid_credentials: 'Invalid email or password.',
    email_not_confirmed: 'Please confirm your email address before logging in. Check your inbox for the confirmation link.',
    locked_out: 'Too many failed attempts. Please wait a few minutes and try again.',
    network: 'Unable to reach the server. Check your connection and try again.',
    server: 'Something went wrong on our side. Please try again later.',
    unknown: 'Unable to log in. Please try again.',
}

/**
 * Converts an unknown error into a structured login error with a code and message.
 * @param error - The error to convert.
 * @returns An object containing the error code and a user-friendly message.
 */
export function toLoginError(error: unknown): { code: LoginErrorCode, message: string } {
   const code = getCode(error);
   return { code, message: messages[code] };
}

/**
 * Determines the login error code based on the provided error.
 * @param error - The error to evaluate.
 * @returns A LoginErrorCode representing the type of error.
 */
function getCode(error: unknown): LoginErrorCode {
    if (!isAxiosError(error)) return 'unknown';
    if (!error.response) return 'network';  // No response from server, likely a network error

    switch (error.response?.status) {
        case 401: return 'invalid_credentials';
        case 403: return 'email_not_confirmed';
        case 429: return 'locked_out';
        default:
            return error.response?.status >= 500 ? 'server' : 'unknown';
    }
}