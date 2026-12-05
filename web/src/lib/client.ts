import axios from "axios";

const apiClient = axios.create({
    baseURL: '/api',
    withCredentials: true,
    headers: {
        'Content-Type': 'application/json',
    },
});

let unauthorizedHandler: (() => void) | null = null;
export const setUnauthorizedHandler = (handler: (() => void) | null) => {
    unauthorizedHandler = handler;
};

const SELF_HANDLED = ['/api/auth/login', '/api/auth/register', '/api/auth/me', '/api/auth/verify-email', '/api/auth/verify-2fa', '/api/auth/logout'];

apiClient.interceptors.response.use(
    response => response,
    error => {
        const url: string = error.config?.url || '';
        if (error.response?.status === 401 && !SELF_HANDLED.some(p => url.includes(p))) {
            unauthorizedHandler?.();
        }
        return Promise.reject(error);
    }
)

export default apiClient;