import { useState } from 'react';
import axios from 'axios';
import { api } from '../config/api';

const EliminarRegistroDatatable = () => {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const eliminar = async (id: string, apiUrl: string) => {
    setLoading(true);
    setError(null);
    setSuccessMessage(null);

    try {
      await api.delete(`${apiUrl}/${id}`);
      setSuccessMessage('Elemento eliminado con éxito');
      return { success: true };
    } catch (err) {
      console.error('Error al eliminar:', err);
      setError('Hubo un problema al eliminar el elemento');
      return { success: false };
    } finally {
      setLoading(false);
    }
  };

  return { eliminar, loading, error, successMessage };
};

export default EliminarRegistroDatatable;
