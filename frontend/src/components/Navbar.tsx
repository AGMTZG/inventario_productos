import React from 'react';
import { Link } from 'react-router-dom';

const Navbar: React.FC = () => {
    return(
    <>
        <header className="fixed w-full z-10">
            <nav className="bg-white border-b border-gray-200 py-2.5">
                <div className="flex items-center px-4 space-x-4">
                    <a href="#" className="flex items-center">
                        <img src="./images/logo.png" className="mr-3 h-16" alt="Landwind Logo" />
                        <span className="self-center text-xl font-semibold whitespace-nowrap">Ecommerce</span>
                    </a>
                    <div className="flex items-center">
                      <ul className="flex gap-3">
                        <li className="cursor-pointer hover:underline hover:text-blue-500"><Link to="/">Consulta</Link></li>
                        <li className="cursor-pointer hover:underline hover:text-blue-500"><Link to="/productos">Productos</Link></li>   
                      </ul>   
                    </div>
                </div>
            </nav>
        </header>
    </>
    );
}

export default Navbar;
