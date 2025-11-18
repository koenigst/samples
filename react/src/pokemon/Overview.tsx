import { pokemon, type Pokemon } from "./Pokemon";

function OverviewEntry({ pokemon }: { pokemon: Pokemon }) {
    return (
        <li key={pokemon.id}>
            <a href={`./${pokemon.id}`}>{pokemon.name}</a>
        </li>);
}

export default function Overview() {
    return (
        <ul>
            {pokemon.map(p => <OverviewEntry pokemon={p} />)}
        </ul>
    );
}
