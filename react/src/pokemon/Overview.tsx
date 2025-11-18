import { Link } from "react-router";
import { fetchAllPokemon, type Pokemon } from "./Pokemon";
import { useQuery } from "@tanstack/react-query";

function OverviewEntry(params: { pokemon: Pokemon }) {
    const { id, name } = params.pokemon;

    return (
        <li>
            <Link to={`pokemon/${id}`}>{name}</Link>
        </li>);
}

export default function Overview() {
    const { data, isSuccess, } = useQuery({
        queryKey: ['pokemon'],
        queryFn: () => fetchAllPokemon(),
    });

    if (!isSuccess){
        return <p>Loading...</p>
    }

    return (
        <ul>
            {data.map(p => <OverviewEntry key={p.id} pokemon={p} />)}
        </ul>
    );
}
