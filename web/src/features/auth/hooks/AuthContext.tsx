import { authService } from "../api/auth.service";
import { createContext, useContext, useEffect, useState, useCallback } from "react";
import type { User } from "../types/user.types";
import { useQueryClient } from "@tanstack/react-query";
import { setUnauthorizedHandler } from "@/lib/client";

const AuthContext = createContext<{
    user: User | null;
    isAuthenticated: boolean;
    isLoading: boolean;
    checkAuthStatus: () => Promise<void>;
    setAuthUser: (userData: User | null) => void;
    logout: () => void;
} | null>(null);

export const AuthProvider = ({ children }: { children: React.ReactNode }) => {
    const queryClient = useQueryClient();
    const [user, setUser] = useState<User | null>(null);
    const [isLoading, setLoading] = useState(true);

    const isAuthenticated = user !== null;

    const setAuthUser = useCallback((userData: User | null) => {
        setUser(userData);
    }, []);    

    const checkAuthStatus = useCallback(async () => {
        try {
            const response = await authService.me();
            setAuthUser(response.status == 200 ? response.data : null);
        } catch (error) {
            setAuthUser(null);
        } finally {
            setLoading(false);
        }
    }, [setAuthUser]);

    useEffect(() => {
        checkAuthStatus();
    }, [checkAuthStatus]);

    useEffect(() => {
        setUnauthorizedHandler(() => {
            setUser(null);
            queryClient.clear();
        });
        return () => setUnauthorizedHandler(null);
    }, [queryClient]);

    const logout = () => {
        try {
            authService.logout();
        } catch (error) {
            console.error("Logout failed:", error);
        } finally {
            setUser(null);
            queryClient.clear();
        }
    };

    return (
        <AuthContext.Provider value={{ user, isAuthenticated, isLoading, checkAuthStatus, setAuthUser, logout }}>
            {children}
        </AuthContext.Provider>
    );
};

export const useAuth = () => {
    const context = useContext(AuthContext);
    if (!context) {
        throw new Error("useAuth must be used within an AuthProvider");
    }
    return context;
};