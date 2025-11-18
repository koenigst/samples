export type Pokemon = { id: string; name: string; };

const pokemon: Pokemon[] = [
    {id: '1', name: 'Charmander', },
    {id: '2', name: 'Bulbasaur', },
    {id: '3', name: 'Squirtle', },
];

function delay(milliseconds: number): Promise<void> {
    return new Promise(r => setTimeout(r, milliseconds));
}

export async function fetchAllPokemon(): Promise<Pokemon[]> {
    await delay(2000);
    return pokemon;
}

export async function fetchPokemon(id: string): Promise<Pokemon | null> {
    id = id.toLowerCase();
    await delay(2000);
    return pokemon.find(p => p.id === id) ?? null;
}
