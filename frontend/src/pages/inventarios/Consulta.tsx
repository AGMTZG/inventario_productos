import React, { useState, useEffect } from "react";
import { Table } from "../../components/Table";
import Search from "../../components/Search";
import { usePagination } from "../../hooks/UsePagination";
import { useSorting } from "../../hooks/UseSorting";
import { ColumnDef, CellContext } from "@tanstack/react-table";
import ConsultaInventarioDatabase  from "../../services/inventarios/ConsultaInventarioDatabase";
import { getAllTiendas }  from "../../services/tiendas/getAllTiendas";
import { Button } from "flowbite-react";
import { TransferirInventario } from "./TransferirInventario";
import { toast, ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';


interface Product {
  id: string;
  name: string;
  description: string;
  category: string;
  price: string;
  sku: string;
}

interface Store {
  id: string;
  name: string;
  location: string;
}

interface Inventario {
  id: string;
  productId: string;
  storeId: string;
  quantity: string;
  minStock: string;
  product: Product;
  tienda: Store;
  productName?: string;   
  storeName?: string; 
}

export default function Consulta() {
  const [search, setSearch] = useState<string>("");
  const [data, setData] = useState<Inventario[]>([]);
  const [shouldLoadTiendas, setShouldLoadTiendas] = useState<boolean>(true);
  const [loadingTienda, setLoadingTienda] = useState<boolean | null>(null);
  const [tiendas, setTiendas] = useState<string[]>([]);
  const [tiendaSeleccionada, setTiendaSeleccionada] = useState<string | null>(null);
  
  const [transferData, setTransferData] = useState<{
      id: string | null;
      productName: string;
      storeName: string;
      quantity: number;
      minStock: number;
  }>({
      id: null,
      productName: "",
      storeName: "",
      quantity: 0,
      minStock: 0,
  });
  
  const [openModal, setOpenModal] = useState<boolean>(false);


  const cols = [
      {
        id: "id",
        accessorKey: "id",
        header: "ID",
        enableSorting: true,
        cell: ({ row }: { row: { original: Inventario } }) => <span>{row.original.id}</span>,
        onClick: () => onSortingChange([{ id: "id", desc: sorting[0]?.id === "id" ? !sorting[0]?.desc : false }]),
      },
      {
        id: "productName",
        accessorKey: "productName",  
        header: "PRODUCTO",
        enableSorting: true,
        cell: ({ row }: { row: { original: Inventario } }) => <span>{row.original.productName}</span>,
        onClick: () => onSortingChange([{ id: "productName", desc: sorting[0]?.id === "productName" ? !sorting[0]?.desc : false }]),
      },
      {
        id: "storeName",
        accessorKey: "storeName",
        header: "TIENDA",
        enableSorting: true,
        cell: ({ row }: { row: { original: Inventario } }) => <span>{row.original.storeName}</span>,
        onClick: () => onSortingChange([{ id: "storeName", desc: sorting[0]?.id === "storeName" ? !sorting[0]?.desc : false }]),
      },
      {
        id: "quantity",
        accessorKey: "quantity",
        header: "QUANTITY",
        enableSorting: true,
        cell: ({ row }: { row: { original: Inventario } }) => <span>{row.original.quantity}</span>,
        onClick: () => onSortingChange([{ id: "quantity", desc: sorting[0]?.id === "quantity" ? !sorting[0]?.desc : false }]),
      },
      {
        id: "minStock",
        accessorKey: "minStock",
        header: "MINSTOCK",
        enableSorting: true,
        cell: ({ row }: { row: { original: Inventario } }) => <span>{row.original.minStock}</span>,
        onClick: () => onSortingChange([{ id: "minStock", desc: sorting[0]?.id === "minStock" ? !sorting[0]?.desc : false }]),
      },
      {
        id: "actions",
        header: "Acciones",
        enableSorting: false,
        cell: ({ row }: { row: { original: Inventario } }) => (
            <div className="flex gap-2">
                <Button color="blue" size="xs" onClick={() => handleTransfer(row.original.id, row.original.productName ?? "", row.original.storeName ?? "", Number(row.original.quantity) ?? 0, Number(row.original.minStock) ?? 0)}>Transferir</Button>
            </div>
        ),
      },
  ]; 

  const handleTransfer = (id: string, productName: string, storeName: string, quantity: number, minStock: number) => {
    setTransferData({ id, productName, storeName, quantity, minStock });
    setOpenModal(true);
  };

  const handleSearch = (searchValue: string) => {
    console.log(searchValue);
    if(searchValue){
        setSearch(searchValue);
    }else{
        setSearch('');
    }
  };

  const handleActualizarInventario = (updated: Inventario) => {
      const productName = updated.product?.name ?? "";
      const storeName   = updated.tienda?.name  ?? "";
    
      setOpenModal(false);
      setData(prev => {
        
        const newItem: Inventario = {
          ...updated,
          productName,
          storeName,
        };
    
        
        const exists = prev.some(i => i.id === newItem.id);
    
        if (exists) {
          
          return prev.map(i => i.id === newItem.id ? newItem : i);
        } else {
          
          return [...prev, newItem];
        }
      });
  };

  useEffect(() => {
    if (!shouldLoadTiendas) return;
      const getTiendas = async () => {
        setLoadingTienda(true); 

        try {
          const { data: fetchTiendas, loading: cargandoTiendas, error: errorTiendas } = await getAllTiendas();

          if (fetchTiendas) {
            setTiendas(fetchTiendas.items || []);
          } else {
            setTiendas([]);
          }
        } catch (error) {
          console.error("Error de llamada al API: ", error);
          setTiendas([]);
        } finally {
          setLoadingTienda(false);
        }
    };

    getTiendas();
    
    setShouldLoadTiendas(false);
  }, [shouldLoadTiendas]);


  const { limit, onPaginationChange, skip, pagination } = usePagination();
  const { sorting, onSortingChange, field, order } = useSorting();

  // Obtención de datos
  const { data: fetchedData, count, loading, error } = ConsultaInventarioDatabase({
	query: search,
    tiendaSelected: tiendaSeleccionada ?? '',
	pagination: { skip, limit },
	sort: { field, order },
  }) as { data: Inventario[]; count: number; loading: boolean; error?: any };

  useEffect(() => {
    if (fetchedData) {
        const updatedData = fetchedData.map(item => ({
            ...item,
            productName: item.product.name,
            storeName: item.tienda.name,
        }));

        updatedData.forEach((item) => {
           const stock = Number(item.quantity);
           const min = Number(item.minStock);
           if (stock <= min) {
             toast.warn(`⚠️ ${item.productName} en ${item.storeName} tiene stock bajo (${stock})`, {
               toastId: `${item.product.id}-${item.tienda.id}` // evitar duplicados
             });
           }
        });

        setData(updatedData);
        setShouldLoadTiendas(true);
    }
  }, [fetchedData]);

  const handleTiendaChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    setTiendaSeleccionada(e.target.value);
  };

  const revertInformation = () => {
    setTiendaSeleccionada('');
  }


  return (
    <>
      <div className="text-center md:text-left w-full">
        <h1 className="text-3xl font-semibold sm:text-5xl lg:text-6xl mb-5">Inventario</h1>
      </div>
      <div className="flex flex-col md:flex-row space-x-10 items-center">
		 <div className="flex flex-col gap-3">
			<label className="tracking-wide text-md font-semibold mb-1">Seleccione las tiendas</label>
            <div className="flex items-center gap-3">
                <select value={tiendaSeleccionada ?? ''} onChange={handleTiendaChange} className="w-full h-11 rounded-md border border-gray-400 focus:ring-2 focus:ring-cyan-400">
                     <option value="">-- Sin seleccionar --</option>
                     {Array.isArray(tiendas) && tiendas.map((tiendita, index) => (
                        <option key={index} value={tiendita}>{tiendita}</option>
                     ))}
                </select>
                {tiendaSeleccionada && (
                    <div onClick={revertInformation} className="border border-gray-300 rounded-md w-10 h-10 p-2 hover:bg-gray-100 active:bg-gray-200">
                        <svg viewBox="0 0 36 36" xmlns="http://www.w3.org/2000/svg" xmlnsXlink="http://www.w3.org/1999/xlink" aria-hidden="true" role="img" className="cursor-pointer w-full h-full object-cover" preserveAspectRatio="xMidYMid meet"><path fill="#DD2E44" d="M21.533 18.002L33.768 5.768a2.5 2.5 0 0 0-3.535-3.535L17.998 14.467L5.764 2.233a2.498 2.498 0 0 0-3.535 0a2.498 2.498 0 0 0 0 3.535l12.234 12.234L2.201 30.265a2.498 2.498 0 0 0 1.768 4.267c.64 0 1.28-.244 1.768-.732l12.262-12.263l12.234 12.234a2.493 2.493 0 0 0 1.768.732a2.5 2.5 0 0 0 1.768-4.267L21.533 18.002z"></path></svg>
                    </div>
                )}
            </div>
		 </div>
	  </div>
      <Search searchQuery={handleSearch} />
      <Table
        cols={cols} 
        data={data}
        loading={loading}
        onPaginationChange={onPaginationChange}
        onSortingChange={onSortingChange}
        rowCount={count}
        pagination={pagination}
        sorting={sorting}
      />
      {transferData && (
        <TransferirInventario openModal={openModal} setOpenModal={setOpenModal} datos={transferData}  tiendas={tiendas} TransferirProducto={handleActualizarInventario} />
      )}
      <ToastContainer position="top-right" autoClose={4000} />
    </>
  );
}
