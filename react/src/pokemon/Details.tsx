import { useParams } from "react-router";
import { fetchPokemon } from "./Pokemon";
import { useQuery } from "@tanstack/react-query";

export default function Details() {
    const { id } = useParams<'id'>();
    const { data, isSuccess, } = useQuery({
        enabled: !!id,
        queryKey: ['pokemon', id],
        queryFn: () => fetchPokemon(id!),
    });

    if (!isSuccess){
        return <p>Loading...</p>
    }

    return <p>{data?.name ?? 'unknown'}</p>;
}
