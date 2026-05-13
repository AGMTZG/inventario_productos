import { Button, Select, Checkbox, Label, Modal, TextInput } from "flowbite-react";
import React, { useState, useEffect, useRef  } from 'react';
import { useNavigate } from 'react-router-dom';
import Swal from 'sweetalert2';
import withReactContent from 'sweetalert2-react-content';
import TransferirProductoApi from "../../services/inventarios/TransferirProductoApi";

const MySwal = withReactContent(Swal)

interface TransferirProductoProps {
  openModal: boolean;
  setOpenModal: React.Dispatch<React.SetStateAction<boolean>>;
  datos: {
    id: string | null;
    productName: string;
    storeName: string;
    quantity: number;
    minStock: number;
  };
  tiendas: string[];
  TransferirProducto: (TransferirProducto: any) => void;
}

export function TransferirInventario({ openModal, setOpenModal, datos, tiendas, TransferirProducto }: TransferirProductoProps) {
  
  const [Campos, setCampos] = useState<{
      storeName: string;
      cantidad: number;
  }>({
      storeName: '',
      cantidad: 0,
  });

  const [Errores, setErrores] = useState<Record<string, string>>({});

  const [cargandoform, setCargandoform] = useState<boolean>(false);

  const navigate = useNavigate();
  
  const manejarCambio = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
      const { name: fieldName, value } = e.target;

      let newValue: string | number = value;

      if (fieldName === "cantidad") {
        let numericValue = Number(value);

        if (isNaN(numericValue)) numericValue = 0;

        if (numericValue > datos.quantity) {
          numericValue = datos.quantity;
        }

        newValue = numericValue;
      }

      setCampos((prevCampos) => ({
        ...prevCampos,
        [fieldName]: newValue,
      }));

      const erroresActuales = { ...Errores };
      const nuevoError = validar({ ...Campos, [fieldName]: newValue }, fieldName);

      if (nuevoError[fieldName]) {
        erroresActuales[fieldName] = nuevoError[fieldName];
      } else {
        erroresActuales[fieldName] = '';
      }

      setErrores(erroresActuales);
  };

  const validar = (Campos: { storeName: string; cantidad: number }, campo: string = "", esEnvio: boolean = false): Record<string, string> => {
    const errores: Record<string, string> = {};

    if(campo === "storeName" || esEnvio){
        if (!Campos.storeName) {
            errores.storeName= 'La tienda a transferir es obligatoria';
        }         
    }

    if(campo === "cantidad" || esEnvio){
        if (!Campos.cantidad) {
            errores.cantidad = 'La cantidad es requerida.';
        } else {
            const cantidadTransferir = Campos.cantidad;
            const stockDisponible = datos.quantity;
            const minStock = datos.minStock;

            if (cantidadTransferir > stockDisponible) {
                errores.cantidad = `Solo hay ${stockDisponible} unidades disponibles en la tienda de origen.`;
            }
            
            if (cantidadTransferir > (stockDisponible - minStock)) {
                errores.cantidad = `La cantidad a transferir no puede superar las unidades disponibles después de cumplir con el mínimo de stock (${minStock}) en la tienda de destino.`;
            }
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
            formData.append(key, String(value));
        }
        try {
            const { success, message, origen, destino} = await TransferirProductoApi(Number(datos.id), formData);
            if(success){
                const result = await MySwal.fire({
                    title: <p>¡Éxito!</p>,   
                    text: message,
                    icon: 'success',
                    confirmButtonText: 'OK',   
                });
        
                if (result.isConfirmed) {
                    TransferirProducto(origen);
                    TransferirProducto(destino);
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
          <h3 className="text-xl font-medium text-gray-900 dark:text-white">Transferir producto</h3>
          <div className="mb-2">
            <p><strong>Producto:</strong> {datos.productName}</p>
            <p><strong>Cantidad disponible:</strong> {datos.quantity}</p>
            <p><strong>Mínimo Stock:</strong> {datos.minStock}</p>
          </div>
          <form onSubmit={manejarEnvio}>
              <div>
                <div className="mb-2 block">
                  <Label htmlFor="name" value="Tienda a transferir" />
                </div>
                <Select id="storeName" name="storeName" value={Campos.storeName} onChange={manejarCambio}>
                    <option value="">-- Sin seleccionar --</option>
                    {Array.isArray(tiendas) && tiendas
                      .filter(tienda => tienda !== datos.storeName)
                      .map((tiendita, index) => (
                        <option key={index} value={tiendita}>{tiendita}</option>
                    ))}
                </Select>
                {Errores.storeName && <p className="text-red-500">{Errores.storeName}</p>}
              </div>
              <div>
                <div className="mb-2 block">
                  <Label htmlFor="range" value="cantidad" />
                </div>
                <TextInput type="number" max={datos.quantity} id="cantidad" name="cantidad" value={Campos.cantidad} onChange={manejarCambio} />
                {Errores.cantidad && <p className="text-red-500">{Errores.cantidad}</p>}
              </div>
              
              <div className="mt-2 w-full">
                <Button type="submit">Transferir Producto</Button>
              </div>
          </form>
        </div>
      </Modal.Body>
    </Modal>
  );
}
