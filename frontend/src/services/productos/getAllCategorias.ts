import axios from 'axios';
import { api } from '../../config/api';

const API_URL = "/api/products/Todascategorias";

export const getAllCategorias = async () => {
    try {
        const response = await api.get(API_URL); 
        return { data: response.data, loading: false, error: null };
    } catch (error: any) {
        console.error("Error al obtener categorías: ", error);
        const errorMessage = error.response?.data?.message || error.message || "Error desconocido";
        return { data: null, loading: false, error: errorMessage };
    }
};
