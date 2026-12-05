import { useState } from "react";
import type { AxiosResponse } from "axios";
import type { BaseQueryFilter, PageResult } from "../types";
import { useDebouncedValue } from "./useDebouncedValue";
import { keepPreviousData, useQuery } from "@tanstack/react-query";

export function useListQuery<TItem, TFilter extends BaseQueryFilter>(
    key: string,
    fetcher: (filter: TFilter) => Promise<AxiosResponse<PageResult<TItem>>>,
    options: { initialFilter?: Partial<TFilter>; pageSize?: number } = {},
) {
    const [searchTerm, setSearchTermState] = useState('');
    const [extraFilter, setExtraFilterState] = useState<Partial<TFilter>>(options.initialFilter || {});
    const [pageNumber, setPageNumber] = useState(1);
    const debouncedSearch = useDebouncedValue(searchTerm, 300);

    const setSearchTerm = (value: string) => { setSearchTermState(value); setPageNumber(1); };
    const setExtraFilter = (patch: Partial<TFilter>) => { setExtraFilterState(p => ({ ...p, ...patch })); setPageNumber(1); };

    const filter = {
        ...extraFilter,
        searchTerm: debouncedSearch.trim() || undefined,
        pageNumber,
        pageSize: options.pageSize ?? 20,
    } as TFilter;

    const query = useQuery({
        queryKey: [key, filter],
        queryFn: async () => (await fetcher(filter)).data,
        placeholderData: keepPreviousData
    });

    return {
        items: query.data?.items ?? [],
        totalCount: query.data?.totalCount ?? 0,
        isLoading: query.isLoading,
        isError: query.isError,
        searchTerm,
        setSearchTerm,
        extraFilter,
        setExtraFilter,
        pageNumber,
        setPageNumber,
    };
}