import React from 'react';
import { BrowserRouter as Router, Route, Routes } from 'react-router-dom';
import Consulta from './pages/inventarios/Consulta';
import ConsultaProducto from './pages/productos/ConsultaProducto';
import Navbar from './components/Navbar';


const App: React.FC = () => {
  return (
    <Router>
      {/* Menú simplista */}
      <Navbar />  

      <div className="pt-24 px-10">
        {/* Rutas para cada página */}
        <Routes>
          <Route path="/" element={<Consulta />} />
          <Route path="/productos" element={<ConsultaProducto />} />
        </Routes>
      </div>
    </Router>
  );
};

export default App;
