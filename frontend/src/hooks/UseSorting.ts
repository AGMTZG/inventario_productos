import { useState } from "react";

interface Sorting {
  id: string;
  desc: boolean;
}

export function useSorting(initialField: string = "id", initialOrder: "ASC" | "DESC" = "ASC") {
  const [sorting, setSorting] = useState<Sorting[]>([
    { id: initialField, desc: initialOrder === "DESC" },
  ]);

  return {
    sorting,
    onSortingChange: setSorting,
    order: !sorting.length ? initialOrder : sorting[0].desc ? "DESC" : "ASC",
    field: sorting.length ? sorting[0].id : initialField,
  };
}
