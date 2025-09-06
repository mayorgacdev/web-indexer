"use client";

import { WebsiteDocument, PaginationInfo } from "../types/api";
import { useState } from "react";

interface SearchResultsProps {
  results: WebsiteDocument[];
  pagination: PaginationInfo;
  onPageChange: (page: number) => void;
  loading?: boolean;
}

export default function SearchResults({
  results,
  pagination,
  onPageChange,
  loading,
}: SearchResultsProps) {
  const [currentPage, setCurrentPage] = useState(pagination.page);

  const handlePageChange = (page: number) => {
    setCurrentPage(page);
    onPageChange(page);
  };

  const formatDate = (timestamp: number) => {
    return new Date(timestamp * 1000).toLocaleDateString("es-ES", {
      year: "numeric",
      month: "short",
      day: "numeric",
    });
  };

  const getPageNumbers = () => {
    const pages = [];
    const totalPages = pagination.totalPages;
    const current = currentPage;

    // Show up to 10 page numbers like Google
    let start = Math.max(1, current - 4);
    let end = Math.min(totalPages, current + 5);

    // Adjust if we're near the beginning or end
    if (current <= 5) {
      end = Math.min(10, totalPages);
    }
    if (current >= totalPages - 4) {
      start = Math.max(1, totalPages - 9);
    }

    for (let i = start; i <= end; i++) {
      pages.push(i);
    }

    return pages;
  };

  if (loading) {
    return (
      <div className="space-y-6">
        {[...Array(5)].map((_, i) => (
          <div key={i} className="animate-pulse">
            <div className="flex items-start space-x-3 mb-3">
              <div className="w-4 h-4 bg-gray-200 rounded mt-1"></div>
              <div className="flex-1 space-y-2">
                <div className="h-4 bg-gray-200 rounded w-3/4"></div>
                <div className="h-3 bg-gray-200 rounded w-1/2"></div>
                <div className="h-3 bg-gray-200 rounded w-full"></div>
                <div className="h-3 bg-gray-200 rounded w-2/3"></div>
              </div>
            </div>
            <div className="h-px bg-gray-100"></div>
          </div>
        ))}
      </div>
    );
  }

  if (results.length === 0) {
    return (
      <div className="text-center py-16">
        <div className="w-16 h-16 bg-gray-100 rounded-full flex items-center justify-center mx-auto mb-4">
          <svg
            className="w-8 h-8 text-gray-400"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
            />
          </svg>
        </div>
        <h3 className="text-lg font-medium text-gray-900 mb-2">
          No se encontraron resultados
        </h3>
        <p className="text-gray-500">
          Intenta con diferentes términos de búsqueda
        </p>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Results */}
      <div className="space-y-6">
        {results.map((result, index) => (
          <div key={result.id} className="group">
            <div className="flex items-start space-x-3">
              {/* Favicon */}
              <div className="flex-shrink-0 mt-1">
                <img
                  src={result.favicon_url}
                  alt={`${result.title} favicon`}
                  className="w-4 h-4"
                  onError={(e) => {
                    (e.target as HTMLImageElement).src =
                      "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMTYiIGhlaWdodD0iMTYiIHZpZXdCb3g9IjAgMCAxNiAxNiIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHBhdGggZD0iTTggMkM0LjY5IDIgMiA0LjY5IDIgOFM0LjY5IDE0IDggMTRTMTQgMTEuMzEgMTQgOFMxMS4zMSAyIDggMloiIGZpbGw9IiM2NjYiLz4KPC9zdmc+Cg==";
                  }}
                />
              </div>

              {/* Content */}
              <div className="flex-1 min-w-0">
                {/* URL */}
                <div className="flex items-center space-x-2 mb-1">
                  <span className="text-sm text-green-700 truncate">
                    {result.url}
                  </span>
                  <span className="text-gray-400">•</span>
                  <span className="text-xs text-gray-500">
                    {result.page_count} páginas
                  </span>
                </div>

                {/* Title */}
                <h3 className="text-xl text-blue-600 hover:text-blue-800 hover:underline cursor-pointer mb-2 leading-tight">
                  <a
                    href={result.url}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="group-hover:underline"
                  >
                    {result.title}
                  </a>
                </h3>

                {/* Description */}
                <p className="text-sm text-gray-600 leading-relaxed mb-2">
                  {result.description}
                </p>

                {/* Metadata */}
                <div className="flex items-center space-x-4 text-xs text-gray-500">
                  <span>Creado: {formatDate(result.created_at)}</span>
                  <span>•</span>
                  <span>Por: {result.created_by}</span>
                </div>
              </div>
            </div>

            {/* Divider */}
            {index < results.length - 1 && (
              <div className="h-px bg-gray-100 mt-6"></div>
            )}
          </div>
        ))}
      </div>

      {/* Google-style Pagination */}
      {pagination.totalPages > 1 && (
        <div className="flex items-center justify-center space-x-2 pt-8">
          {/* Previous Button */}
          <button
            onClick={() => handlePageChange(currentPage - 1)}
            disabled={currentPage === 1}
            className="flex items-center px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
          >
            <svg
              className="w-4 h-4 mr-2"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M15 19l-7-7 7-7"
              />
            </svg>
            Anterior
          </button>

          {/* Page Numbers */}
          <div className="flex items-center space-x-1">
            {getPageNumbers().map((page, index) => (
              <div key={page} className="flex items-center">
                {index > 0 && getPageNumbers()[index - 1] !== page - 1 && (
                  <span className="px-2 text-gray-400">...</span>
                )}
                <button
                  onClick={() => handlePageChange(page)}
                  className={`px-3 py-2 text-sm font-medium rounded-lg transition-colors ${
                    page === currentPage
                      ? "bg-blue-600 text-white"
                      : "text-gray-700 hover:bg-gray-100"
                  }`}
                >
                  {page}
                </button>
              </div>
            ))}
          </div>

          {/* Next Button */}
          <button
            onClick={() => handlePageChange(currentPage + 1)}
            disabled={currentPage === pagination.totalPages}
            className="flex items-center px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
          >
            Siguiente
            <svg
              className="w-4 h-4 ml-2"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M9 5l7 7-7 7"
              />
            </svg>
          </button>
        </div>
      )}
    </div>
  );
}
