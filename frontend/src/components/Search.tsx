import React, { useState, ChangeEvent } from 'react';

interface SearchProps {
  searchQuery: (query: string) => void;
}

export default function Search({ searchQuery }: SearchProps) {
  const [searchValue, setSearchValue] = useState<string>('');

  function getSearchValue(event: ChangeEvent<HTMLInputElement>) {
    const value = event.target.value;
    setSearchValue(value);
    searchQuery(value);
  }

  const revertSearchInformation = () => {
    setSearchValue('');
    searchQuery('');
  }

  return (
    <>
      <div className="mt-5">
        <div className="flex items-center gap-3">
            <div className="relative w-full max-w-md">
              <input
                type="text"
                placeholder="Buscar..."
                className="border rounded-md p-2 pl-10 pr-4 mb-2 w-full focus:ring-2 focus:ring-cyan-400"
                value={searchValue}
                onChange={getSearchValue}
              />
              <svg
                className="absolute left-3 top-[44%] transform -translate-y-1/2 w-5 h-5 text-gray-500"
                xmlns="http://www.w3.org/2000/svg"
                fill="none"
                viewBox="0 0 24 24"
                stroke="currentColor"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M10 16a6 6 0 100-12 6 6 0 000 12zm6 0l4 4"
                />
              </svg>
            </div>
            {searchValue && (
                <div onClick={revertSearchInformation} className="-mt-2 border border-gray-300 rounded-md w-10 h-10 p-2 hover:bg-gray-100 active:bg-gray-200">
                    <svg viewBox="0 0 36 36" xmlns="http://www.w3.org/2000/svg" xmlnsXlink="http://www.w3.org/1999/xlink" aria-hidden="true" role="img" className="cursor-pointer w-full h-full object-cover" preserveAspectRatio="xMidYMid meet"><path fill="#DD2E44" d="M21.533 18.002L33.768 5.768a2.5 2.5 0 0 0-3.535-3.535L17.998 14.467L5.764 2.233a2.498 2.498 0 0 0-3.535 0a2.498 2.498 0 0 0 0 3.535l12.234 12.234L2.201 30.265a2.498 2.498 0 0 0 1.768 4.267c.64 0 1.28-.244 1.768-.732l12.262-12.263l12.234 12.234a2.493 2.493 0 0 0 1.768.732a2.5 2.5 0 0 0 1.768-4.267L21.533 18.002z"></path></svg>
                </div>
            )}
        </div>
      </div>
    </>
  );
}
