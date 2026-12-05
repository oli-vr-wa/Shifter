export type PageResult<T> = {
    items: T[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
};

export type BaseQueryFilter = {
    searchTerm?: string;
    pageNumber?: number;
    pageSize?: number;
    sortColumn?: string;
    sortDescending?: boolean;
};