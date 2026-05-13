import React, { useState, useEffect } from "react";
import { Button } from "flowbite-react";
import { CrearProducto } from "./CrearProducto";
import { EditarProducto } from "./EditarProducto";
import ConsultaProductoDatabase  from "../../services/productos/ConsultaProductoDatabase";
import { Table } from "../../components/Table";
import Search from "../../components/Search";
import { usePagination } from "../../hooks/UsePagination";
import { useSorting } from "../../hooks/UseSorting";
import { ColumnDef, CellContext } from "@tanstack/react-table";
import EliminarRegistroDatatable from '../../services/EliminarRegistroDatatable';
import Swal from 'sweetalert2';
import withReactContent from 'sweetalert2-react-content';
import { getAllCategorias }  from "../../services/productos/getAllCategorias";

const MySwal = withReactContent(Swal)

interface  Producto {
  id: string;
  name: string;
  description: string;
  category: string;
  price: string;
  sku: string;
  [key: string]: string | number; 
}

export default function ConsultaProducto() {

  const apiEliminarUrl = '/api/products';

  const [data, setData] = useState<Producto[]>([]);
  const [search, setSearch] = useState<string>("");
  const [openModal, setOpenModal] = useState<boolean>(false);
  const [openEditarModal, setOpenEditarModal] = useState<boolean>(false);
  const [productoSeleccionado, setProductoSeleccionado] = useState<Producto | null>(null);
  const { eliminar, loading: loadingEliminar, error: errorEliminar, successMessage } = EliminarRegistroDatatable();
  const [loadingConsulta, setLoadingConsulta] = useState<boolean | null>(null);
  const [shouldLoadCategorias, setShouldLoadCategorias] = useState<boolean>(true);
  const [categorias, setCategorias] = useState<string[]>([]);
  const [categoriaSeleccionada, setCategoriaSeleccionada] = useState<string | null>(null);

  const cols = [
      {
        id: "id",
        accessorKey: "id",
        header: "ID",
        enableSorting: true,
        cell: ({ row }: { row: { original: Producto } }) => <span>{row.original.id}</span>,
        onClick: () => onSortingChange([{ id: "id", desc: sorting[0]?.id === "id" ? !sorting[0]?.desc : false }]),
      },
      {
        id: "name",
        accessorKey: "name",
        header: "NAME",
        enableSorting: true,
        cell: ({ row }: { row: { original: Producto } }) => <span>{row.original.name}</span>,
        onClick: () => onSortingChange([{ id: "name", desc: sorting[0]?.id === "name" ? !sorting[0]?.desc : false }]),
      },
      {
        id: "description",
        accessorKey: "description",
        header: "DESCRIPTION",
        enableSorting: true,
        cell: ({ row }: { row: { original: Producto } }) => <span>{row.original.description}</span>,
        onClick: () => onSortingChange([{ id: "description", desc: sorting[0]?.id === "description" ? !sorting[0]?.desc : false }]),
      },
      {
        id: "category",
        accessorKey: "category",
        header: "CATEGORY",
        enableSorting: true,
        cell: ({ row }: { row: { original: Producto } }) => <span>{row.original.category}</span>,
        onClick: () => onSortingChange([{ id: "category", desc: sorting[0]?.id === "category" ? !sorting[0]?.desc : false }]),
      },
      {
        id: "price",
        accessorKey: "price",
        header: "PRICE",
        enableSorting: true,
        cell: ({ row }: { row: { original: Producto } }) => <span>{row.original.price}</span>,
        onClick: () => onSortingChange([{ id: "price", desc: sorting[0]?.id === "price" ? !sorting[0]?.desc : false }]),
      },
      {
        id: "sku",
        accessorKey: "sku",
        header: "SKU",
        enableSorting: true,
        cell: ({ row }: { row: { original: Producto } }) => <span>{row.original.sku}</span>,
        onClick: () => onSortingChange([{ id: "sku", desc: sorting[0]?.id === "sku" ? !sorting[0]?.desc : false }]),
      },
      {
        id: "actions",
        header: "Acciones",
        enableSorting: false,
        cell: ({ row }: { row: { original: Producto } }) => (
            <div className="flex gap-2">
                <Button color="yellow" size="xs" onClick={() => handleEdit(row.original)}>Editar</Button>
                <Button color="red" size="xs" onClick={() => handleDelete(row.original.id)}>Eliminar</Button>
            </div>
        ),
      },
  ]; 

  const handleEdit = (producto: Producto) => {
     setProductoSeleccionado(producto);
     setOpenEditarModal(true);
  };

  const handleDelete = async (id: string) => {
     const pregunta = await MySwal.fire({
        title: <p>¡Advertencia!</p>,   
        text: "Está seguro que desea eliminar?",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'OK',
        cancelButtonText: 'Cancelar',
     });
        
     if (pregunta.isConfirmed) {
        const result = await eliminar(id, apiEliminarUrl);
        if (result.success) {
            setData((prevData) => prevData.filter((producto) => producto.id !== id));
        }else{
            await MySwal.fire({
                title: <p>¡Ocurrió un error!</p>,   
                text: errorEliminar || "Ocurrió un error desconocido.",
                icon: 'error',
                confirmButtonText: 'OK',
            });
        }
     }else{
        await MySwal.fire({
            title: <p>¡Operación cancelada!</p>,   
            text: "La operación se ha cancelado",
            icon: 'error',
            confirmButtonText: 'OK',
        });
     }
  };

  const handleSearch = (searchValue: string) => {
    setSearch(searchValue);
  };

  const crearProducto = (nuevoProducto: Producto) => {
    setOpenModal(false);
    setData((prevData) => {
        return [...prevData, nuevoProducto];
    });
  };

  const actualizarProducto = (productoActualizado: any) => {
      setOpenEditarModal(false);
      setData((prevData) => {
        return prevData.map((producto) =>
          producto.id === productoActualizado.id ? productoActualizado : producto
        );
      });
  };

  useEffect(() => {
    if (!shouldLoadCategorias) return;
      const getCategorias = async () => {
        setLoadingConsulta(true); 

        try {
          const { data: fetchCategorias, loading: cargandoCategorias, error: errorCategorias } = await getAllCategorias();

          if (fetchCategorias) {
            setCategorias(fetchCategorias.items || []);
          } else {
            setCategorias([]);
          }
        } catch (error) {
          console.error("Error de llamada al API: ", error);
          setCategorias([]);
        } finally {
          setLoadingConsulta(false);
        }
    };

    getCategorias();
    
    setShouldLoadCategorias(false);
  }, [shouldLoadCategorias]);

  const { limit, onPaginationChange, skip, pagination } = usePagination();
  const { sorting, onSortingChange, field, order } = useSorting();

  const handleCategoriaChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    setCategoriaSeleccionada(e.target.value);
  };

  // Obtención de datos
  const { data: fetchedData, count, loading, error } = ConsultaProductoDatabase({
	query: search,
    categoriaSelected: categoriaSeleccionada ?? '',
	pagination: { skip, limit },
	sort: { field, order },
  }) as { data: Producto[]; count: number; loading: boolean; error?: any };

  useEffect(() => {
    if (fetchedData) {
      setData(fetchedData);
      setShouldLoadCategorias(true);
    }
  }, [fetchedData]);
  
  const revertInformation = () => {
      setCategoriaSeleccionada('');
  }

  return (
    <>
      <div className="text-center md:text-left w-full">
        <h1 className="text-3xl font-semibold sm:text-5xl lg:text-6xl mb-5">Productos</h1>
      </div>
      <div className="flex flex-col md:flex-row space-x-10 items-center">
		 <div className="flex flex-col gap-3">
			<label className="tracking-wide text-md font-semibold mb-1">Seleccione la categoría</label>
            <div className="flex items-center gap-3">
                <select value={categoriaSeleccionada ?? ''} onChange={handleCategoriaChange} className="w-full h-11 rounded-md border border-gray-400 focus:ring-2 focus:ring-cyan-400">
                     <option value="">-- Sin seleccionar --</option>
                     {Array.isArray(categorias) && categorias.map((category, index) => (
                        <option key={index} value={category}>{category}</option>
                     ))}
                </select>
                {categoriaSeleccionada && (
                    <div onClick={revertInformation} className="border border-gray-300 rounded-md w-10 h-10 p-2 hover:bg-gray-100 active:bg-gray-200">
                        <svg viewBox="0 0 36 36" xmlns="http://www.w3.org/2000/svg" xmlnsXlink="http://www.w3.org/1999/xlink" aria-hidden="true" role="img" className="cursor-pointer w-full h-full object-cover" preserveAspectRatio="xMidYMid meet"><path fill="#DD2E44" d="M21.533 18.002L33.768 5.768a2.5 2.5 0 0 0-3.535-3.535L17.998 14.467L5.764 2.233a2.498 2.498 0 0 0-3.535 0a2.498 2.498 0 0 0 0 3.535l12.234 12.234L2.201 30.265a2.498 2.498 0 0 0 1.768 4.267c.64 0 1.28-.244 1.768-.732l12.262-12.263l12.234 12.234a2.493 2.493 0 0 0 1.768.732a2.5 2.5 0 0 0 1.768-4.267L21.533 18.002z"></path></svg>
                    </div>
                )}
            </div>
		 </div>
	  </div>
      <div className="py-2 flex flex-col md:flex-row items-center justify-between">
        <Search searchQuery={handleSearch} />
        <Button className="inline-block py-2 px-4 max-h-[50px] " onClick={() => setOpenModal(true)}>Crear producto</Button>
      </div>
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
      <CrearProducto openModal={openModal} setOpenModal={setOpenModal} crearProducto={crearProducto} />
      {productoSeleccionado && (
        <EditarProducto
          openModal={openEditarModal}
          setOpenModal={setOpenEditarModal}
          id={productoSeleccionado.id}
          name={productoSeleccionado.name}
          description={productoSeleccionado.description}
          price={productoSeleccionado.price}
          category={productoSeleccionado.category}
          sku={productoSeleccionado.sku}
          actualizarProducto={actualizarProducto}
        />
      )}
    </>
  );
}
