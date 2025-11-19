import { createContext, useContext, useReducer } from "react";

type AddPokemonAction = {
    type: 'add';
    id: string;
}

type ResetPokemonAction = {
    type: 'reset';
}

export type PokemonCounterAction = AddPokemonAction | ResetPokemonAction;

const initialState: string[] = [];

function reduce(current: string[], action: PokemonCounterAction) {
    switch (action.type) {
        case 'add': return [...new Set([...current, action.id,]),];
        case 'reset': return initialState;
        default: throw new Error(`Unknown action ${action}.`);
    }
}

export const PokemonCounterContext = createContext<[string[], (action: PokemonCounterAction) => void] | undefined>(undefined);

export function usePokemonCounterReducer() {
    return useReducer(reduce, initialState);
}

export function usePokemonCounter() {
    const context = useContext(PokemonCounterContext);
    if (!context) throw new Error('Missing pokemon counter context');
    return context;
}
