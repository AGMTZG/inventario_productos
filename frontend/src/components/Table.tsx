import {
    createColumnHelper,
    flexRender,
    getCoreRowModel,
    useReactTable,
  } from "@tanstack/react-table";
  import React, { useMemo } from "react";
  import { Pagination } from "./Pagination";
  import { Loader } from "./Loader";

  interface RowData {
    [key: string]: any;  
  }

  const columnHelper = createColumnHelper<RowData>();

  
  interface TableProps {
    cols: {
        id: string;
        header: string;
        enableSorting: boolean;
        cell?: (props: any) => React.ReactElement;
    }[];
    data: RowData[]; 
    loading: boolean;
    onPaginationChange: (pagination: any) => void;
    onSortingChange: (sorting: any) => void;
    rowCount: number;
    pagination: any;
    sorting: any;
  }
 
  export const Table: React.FC<TableProps> = ({
    cols,
    data,
    loading,
    onPaginationChange,
    onSortingChange,
    rowCount,
    pagination,
    sorting,
  }) => {
    const columns = useMemo(
      () =>
        cols.map(({ id, header, enableSorting, cell }) => {
          return columnHelper.accessor(id, {
            header,
            cell: cell || (({ row }) => row.original[id]),
            enableSorting,
          });
        }),
      [cols],
    );
  
    const tableLib = useReactTable({
      data,
      columns,
      getCoreRowModel: getCoreRowModel(),
      manualPagination: true,
      manualSorting: true,
      onPaginationChange,
      onSortingChange,
      state: { pagination, sorting },
      rowCount,
    });
    return (
      <section>
        <table className="min-w-full border-collapse block md:table">
          <thead className="block md:table-header-group">
            {tableLib.getHeaderGroups().map((headerGroup) => (
              <tr className="border border-grey-500 md:border-none block md:table-row absolute -top-full md:top-auto -left-full md:left-auto  md:relative" key={headerGroup.id}>
                {headerGroup.headers.map((header) => (
                  <th className="bg-gray-800 p-2 text-white font-bold text-left block md:table-cell" key={header.id} {...(header.column.getCanSort() ? { onClick: header.column.getToggleSortingHandler() }: {})}>
                    <div className="flex gap-3">
                      {flexRender(
                        header.column.columnDef.header,
                        header.getContext(),
                      )}
  
                      {header.column.getIsSorted() === "asc" ? (
                        <span>
                          <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" strokeWidth="1.5" stroke="currentColor" className="size-4">
                            <path strokeLinecap="round" strokeLinejoin="round" d="m4.5 15.75 7.5-7.5 7.5 7.5" />
                          </svg>
                        </span>
                      ) : header.column.getIsSorted() === "desc" ? (
                        <span>
                          <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" strokeWidth="1.5" stroke="currentColor" className="size-4">
                            <path strokeLinecap="round" strokeLinejoin="round" d="m19.5 8.25-7.5 7.5-7.5-7.5" />
                          </svg>
                        </span>
                      ) : null}
                    </div>
                  </th>
                ))}
              </tr>
            ))}
          </thead>
          <tbody className="block md:table-row-group">
            {loading ? (
              <tr>
                <td colSpan={cols.length}>
                  <Loader />
                </td>
              </tr>
            ) : (
              tableLib.getRowModel().rows.map((row) => (
                <tr className="odd:bg-white even:bg-[rgb(249,250,251)] hover:bg-[rgb(245,246,247)] border border-grey-500 md:border-none block md:table-row" key={row.id}>
                  {row.getVisibleCells().map((cell) => (
                    <td className="p-2 md:border-b md:border-grey-500 text-left block md:table-cell" key={cell.id}>
                      {cell.column.id !== "actions" ? (
                        <div className="flex justify-between md:block">
                          <span className="inline-block font-bold md:hidden">
                            {typeof cell.column.columnDef.header === "string"
                              ? cell.column.columnDef.header
                              : flexRender(cell.column.columnDef.header, {
                                  column: cell.column,
                                  table: tableLib,
                                  header: undefined as any,
                                })}
                          </span>
                          <span>{flexRender(cell.column.columnDef.cell, cell.getContext())}</span>
                        </div>
                      ) : (
                        <>
                          <span className="inline-block font-bold md:hidden">
                            {typeof cell.column.columnDef.header === "string"
                              ? cell.column.columnDef.header
                              : flexRender(cell.column.columnDef.header, {
                                  column: cell.column,
                                  table: tableLib,
                                  header: undefined as any,
                                })}
                          </span>
                          {flexRender(cell.column.columnDef.cell, cell.getContext())}
                        </>
                      )}
                    </td>
                  ))}
                </tr>
              ))
            )}
          </tbody>
        </table>
        <Pagination tableLib={tableLib} sizes={[5, 10, 20]} />
      </section>
    );
  };
