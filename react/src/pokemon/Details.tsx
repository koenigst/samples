import { useParams } from "react-router";
import { pokemon } from "./Pokemon";

export default function Details() {
    let { id } = useParams<'id'>();
    id = id?.toLowerCase();

    const current = pokemon.find(p => p.id === id);

    return <p>{current?.name ?? 'unknown'}</p>;
}
