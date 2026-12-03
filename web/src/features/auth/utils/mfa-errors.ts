import { isAxiosError } from 'axios';

export type MfaErrorCode =
    | 'invalid_code'
    | 'session_expired'
    | 'locked_out'
    | 'network'
    | 'server'
    | 'unknown';

const messages: Record<MfaErrorCode, string> = {
    invalid_code: 'That code is not valid. Check your authenticator app and try again.',
    session_expired: 'Your login session has expired. Please log in again.',
    locked_out: 'Too many failed attempts. Please wait a few minutes and try again.',
    network: 'Unable to reach the server. Check your connection and try again.',
    server: 'Something went wrong on our side. Please try again later.',
    unknown: 'Unable to verify the code. Please try again.',
};

export function toMfaError(error: unknown): { code: MfaErrorCode; message: string } {
    const code = getCode(error);
    return { code, message: messages[code] };
}

function getCode(error: unknown): MfaErrorCode {
    if (!isAxiosError(error)) return 'unknown';
    if (!error.response) return 'network';

    switch (error.response.status) {
        case 400: return 'invalid_code';
        case 401: return 'session_expired';
        case 429: return 'locked_out';
        default:
            return error.response.status >= 500 ? 'server' : 'unknown';
    }
}