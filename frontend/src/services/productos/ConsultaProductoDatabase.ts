import { useState, useEffect } from "react";
import axios from "axios";
import { api } from '../../config/api';

const API_URL = "/api/products";

interface Pagination {
  limit?: number;
  skip?: number;
}

interface Sort {
  field?: string;
  order?: "ASC" | "DESC";
}

interface APIResponse<T> {
  items: T[];
  total: number;
}

interface UseAPIParams {
  query?: string;
  categoriaSelected?: string;
  pagination?: Pagination;
  sort?: Sort;
}

export default function ConsultaProductoDatabase<T>({
  query = "",
  categoriaSelected = "",
  pagination: { limit = 10, skip = 0 } = {},
  sort: { field = "id", order = "ASC" } = {},
}: UseAPIParams = {}) {
  const [data, setData] = useState<T[]>([]);
  const [count, setCount] = useState<number>(0);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<Error | null>(null);

  useEffect(() => {
    const fetchData = async () => {
      setLoading(true);
      setError(null);

      try {
        const response = await api.get<APIResponse<T>>(
          API_URL,
          {
            params: {
              query,
              categoriaSelected,
              limit,
              skip,
              sortField: field,
              sortOrder: order,
            },
          }
        );

        setData(response.data.items);
        setCount(response.data.total);
      } catch (err) {
        setError(err as Error);
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, [query, categoriaSelected, limit, skip, field, order]);

  return { data, count, loading, error };
}
