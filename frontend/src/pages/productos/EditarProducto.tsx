import { Button, Checkbox, Label, Modal, TextInput } from "flowbite-react";
import React, { useState, useEffect, useRef  } from 'react';
import { useNavigate } from 'react-router-dom';
import Swal from 'sweetalert2';
import withReactContent from 'sweetalert2-react-content';
import EditarProductoApi from "../../services/productos/EditarProductoApi";

const MySwal = withReactContent(Swal)

interface EditarProductoProps {
  openModal: boolean;
  setOpenModal: React.Dispatch<React.SetStateAction<boolean>>;
  id: string;
  name: string;
  description: string;
  price: string;
  category: string;
  sku: string;
  actualizarProducto: (productoActualizado: any) => void;
}

export function EditarProducto({ openModal, setOpenModal, id, name, description, price, category, sku, actualizarProducto}: EditarProductoProps) {
  
  const [Campos, setCampos] = useState<{
      name: string;
      description: string;
      category: string;
      price: string;
      sku: string;
  }>({
      name: name,
      description: description,
      category: category,
      price: price,
      sku: sku,
  });

  const [Errores, setErrores] = useState<Record<string, string>>({});

  const [cargandoform, setCargandoform] = useState<boolean>(false);

  const navigate = useNavigate();
  
  const manejarCambio = async (e: React.ChangeEvent<HTMLInputElement>) => {
        const { name: fieldName, value } = e.target;

        // Actualiza el estado del campo
        setCampos((prevCampos) => ({
            ...prevCampos,
            [fieldName]: value
        }));

        const erroresActuales = { ...Errores };

        const nuevoError = validar({ ...Campos, [fieldName]: value }, fieldName);

        if (nuevoError[fieldName]) {
            erroresActuales[fieldName] = nuevoError[fieldName];
        } else {
            erroresActuales[fieldName] = '';
        }

        setErrores(erroresActuales);
  };

  const validar = (Campos: { [key: string]: string }, campo: string = "", esEnvio: boolean = false): Record<string, string> => { 
    const errores: Record<string, string> = {};

    if(campo === "name" || esEnvio){
        if (!Campos.name) {
            errores.name = 'El nombre del producto es requerido.';
        }         
    }

    if(campo === "description" || esEnvio){
        if (!Campos.description) {
            errores.description = 'La descripción es requerida.';
        }         
    }

    if(campo === "category" || esEnvio){
        if (!Campos.category) {
            errores.category = 'La categoría es requerida.';
        }         
    }

    if(campo === "price" || esEnvio){
        if (!Campos.price) {
            errores.price = 'El precio es requerido.';
        }         
    }

    if(campo === "sku" || esEnvio){
        if (!Campos.sku) {
            errores.sku = 'La código del producto es requerido.';
        }         
    }
    
            
    return errores;
  };

  const manejarEnvio = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    const erroresEnTiempoReal = { ...Errores };
    const erroresDeEnvio = validar(Campos, "", true);

    const erroresCombinados = { ...erroresEnTiempoReal, ...erroresDeEnvio };
    setErrores(erroresCombinados);

    const erroresFiltrados = Object.fromEntries(
        Object.entries(erroresCombinados).filter(([_, value]) => value)
    );

    if (Object.keys(erroresFiltrados).length === 0) {
        console.log('Formulario enviado con éxito', Campos);

        setCargandoform(true);
        const formData = new FormData();
        for (const [key, value] of Object.entries(Campos)) {
            formData.append(key, value);
        }
        try {
            const idNumber = Number(id);
            const { success, message, product } = await EditarProductoApi(idNumber, formData);
            if(success){
                const result = await MySwal.fire({
                    title: <p>¡Éxito!</p>,   
                    text: message,
                    icon: 'success',
                    confirmButtonText: 'OK',   
                });
        
                if (result.isConfirmed) {
                   actualizarProducto(product);
                }
            }else{
                const result = await MySwal.fire({
                    title: <p>¡Error!</p>,   
                    text: message,
                    icon: 'error',
                    confirmButtonText: 'OK',   
                });
            }
        } catch (err) {
            console.error('Error en la llamada a la API:', err);
            const errorMessage = 'Hubo un error al procesar la solicitud.';
            const result = await MySwal.fire({
                title: <p>¡Error!</p>,   
                text: errorMessage,
                icon: 'error',
                confirmButtonText: 'OK',   
            });
        } finally {
            setCargandoform(false); 
        }
    } else {
        console.log('Hay errores en el formulario', erroresFiltrados);
    }
  };

  function onCloseModal() {
    setOpenModal(false);
  }

  return (
    <Modal show={openModal} size="md" onClose={onCloseModal} popup>
      <Modal.Header />
      <Modal.Body>
        <div className="space-y-6">
          <h3 className="text-xl font-medium text-gray-900 dark:text-white">Editar producto</h3>
          <form onSubmit={manejarEnvio}>
              <div>
                <div className="mb-2 block">
                  <Label htmlFor="name" value="Nombre del producto" />
                </div>
                <TextInput id="name" name="name"  placeholder="ex. Leche" value={Campos.name} onChange={manejarCambio}/>
                {Errores.name && <p className="text-red-500">{Errores.name}</p>}
              </div>
              <div>
                <div className="mb-2 block">
                  <Label htmlFor="description" value="Descripción" />
                </div>
                <TextInput id="description" name="description" placeholder="ex. Marca Lala" value={Campos.description} onChange={manejarCambio} />
                {Errores.description && <p className="text-red-500">{Errores.description}</p>}
              </div>
              <div>
                <div className="mb-2 block">
                  <Label htmlFor="category" value="Categoría" />
                </div>
                <TextInput id="category" name="category" placeholder="ex. Lacteos" value={Campos.category} onChange={manejarCambio} />
                {Errores.category && <p className="text-red-500">{Errores.category}</p>}
              </div>
              <div>
                <div className="mb-2 block">
                  <Label htmlFor="price" value="Precio" />
                </div>
                <TextInput id="price" name="price" placeholder="ex. 24.55" value={Campos.price} onChange={manejarCambio} />
                {Errores.price && <p className="text-red-500">{Errores.price}</p>}
              </div>
              <div>
                <div className="mb-2 block">
                  <Label htmlFor="sku" value="Código de producto" />
                </div>
                <TextInput id="sku" name="sku" placeholder="ex. AB72YQA" value={Campos.sku} onChange={manejarCambio} />
                {Errores.sku && <p className="text-red-500">{Errores.sku}</p>}
              </div>
              
              <div className="mt-2 w-full">
                <Button type="submit">Editar producto</Button>
              </div>
          </form>
        </div>
      </Modal.Body>
    </Modal>
  );
}
