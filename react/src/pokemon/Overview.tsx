import { Link } from "react-router";
import { pokemon, type Pokemon } from "./Pokemon";

function OverviewEntry(params: { pokemon: Pokemon }) {
    const { id, name } = params.pokemon;

    return (
        <li>
            <Link to={`pokemon/${id}`}>{name}</Link>
        </li>);
}

export default function Overview() {
    return (
        <ul>
            {pokemon.map(p => <OverviewEntry key={p.id} pokemon={p} />)}
        </ul>
    );
}
