import { useState } from "react";

interface Pagination {
  pageSize: number;
  pageIndex: number;
}

export function usePagination(initialSize: number = 5) {
  // Definimos el tipo del estado como Pagination
  const [pagination, setPagination] = useState<Pagination>({
    pageSize: initialSize,
    pageIndex: 0,
  });

  const { pageSize, pageIndex } = pagination;

  return {
    onPaginationChange: setPagination,
    pagination,
    limit: pageSize,
    skip: pageSize * pageIndex,
  };
}
