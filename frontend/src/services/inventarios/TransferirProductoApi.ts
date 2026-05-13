import axios from 'axios';
import { api } from '../../config/api';

const API_URL = '/api/inventarios';

export default async function TransferirProductoApi(id: number, formData: FormData) {
    try {
        const response = await api.put(`${API_URL}/${id}`, formData, {
            headers: {
               'Content-Type': 'multipart/form-data',
            }
        });

        return response.data;
    } catch (error: any) {        
        console.error('Error en la solicitud a la API:', error);

        let errorMessage = 'Error inesperado.';

        // Verifica si hay respuesta y maneja el error
        if (error.response) {
            // La solicitud se hizo y el servidor respondió con un código de error
            errorMessage = error.response.data.message || 'Error en la conexión a la API.';
        } else if (error.request) {
            // La solicitud se hizo pero no se recibió respuesta
            errorMessage = 'No se recibió respuesta del servidor.';
        } else {
            // Ocurrió un error al configurar la solicitud
            errorMessage = 'Error en la configuración de la solicitud.';
        }

        return {
            success: false,
            message: errorMessage
        };
    }
}
