import { createContext, useContext } from "react";

export const UserContext = createContext<[string, (value: string) => void] | undefined>(undefined);

export function useUserContext(): [string, (value: string) => void] {
    const context = useContext(UserContext);
    if (!context) throw new Error('No user context provided.');
    return context;
}
