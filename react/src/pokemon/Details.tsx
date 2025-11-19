import { useParams } from "react-router";
import { fetchPokemon } from "./Pokemon";
import { useQuery } from "@tanstack/react-query";
import { usePokemonCounter } from "./Counter";
import { useEffect } from "react";

export default function Details() {
    const { id } = useParams<'id'>();
    const [, dispatchPokemonCounter] = usePokemonCounter();
    const { data, isSuccess, } = useQuery({
        enabled: !!id,
        queryKey: ['pokemon', id],
        queryFn: () => fetchPokemon(id!),
    });

    useEffect(
        () => {
            if (isSuccess && data) {
                dispatchPokemonCounter({ type: 'add', id: data.id });
            }
        },
        [dispatchPokemonCounter, isSuccess, data,]);

    if (!isSuccess) {
        return <p>Loading...</p>
    }

    return <p>{data?.name ?? 'unknown'}</p>;
}
