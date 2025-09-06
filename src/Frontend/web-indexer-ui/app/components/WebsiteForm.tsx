'use client';

import { useState } from 'react';
import { CreateWebsiteRequest, ApiResponse, WebsiteInfo } from '../types/api';
import { apiService } from '../services/api';

interface WebsiteFormProps {
  onWebsiteCreated: () => void;
}

export default function WebsiteForm({ onWebsiteCreated }: WebsiteFormProps) {
  const [formData, setFormData] = useState<CreateWebsiteRequest>({
    url: '',
    title: '',
    description: '',
    faviconUrl: ''
  });
  const [loading, setLoading] = useState(false);
  const [response, setResponse] = useState<ApiResponse<WebsiteInfo> | null>(null);

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setResponse(null);

    try {
      const result = await apiService.createWebsite(formData);
      setResponse(result);
      
      if (result.isSuccess) {
        setFormData({
          url: '',
          title: '',
          description: '',
          faviconUrl: ''
        });
        onWebsiteCreated();
      }
    } catch (error) {
      setResponse({
        isSuccess: false,
        data: null,
        message: 'Error de conexión',
        errors: [error instanceof Error ? error.message : 'Error desconocido'],
        timestamp: new Date().toISOString()
      });
    } finally {
      setLoading(false);
    }
  };

  const resetForm = () => {
    setFormData({
      url: '',
      title: '',
      description: '',
      faviconUrl: ''
    });
    setResponse(null);
  };

  return (
    <div className="space-y-6">
      <form onSubmit={handleSubmit} className="space-y-6">
        {/* URL Field */}
        <div className="space-y-2">
          <label htmlFor="url" className="block text-sm font-medium text-gray-700">
            URL del sitio web *
          </label>
          <input
            type="url"
            id="url"
            name="url"
            value={formData.url}
            onChange={handleInputChange}
            required
            className="w-full px-4 py-3 border border-gray-300 rounded-lg shadow-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition-all duration-200"
            placeholder="https://example.com"
          />
        </div>

        {/* Title Field */}
        <div className="space-y-2">
          <label htmlFor="title" className="block text-sm font-medium text-gray-700">
            Título del sitio *
          </label>
          <input
            type="text"
            id="title"
            name="title"
            value={formData.title}
            onChange={handleInputChange}
            required
            className="w-full px-4 py-3 border border-gray-300 rounded-lg shadow-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition-all duration-200"
            placeholder="Título del sitio web"
          />
        </div>

        {/* Description Field */}
        <div className="space-y-2">
          <label htmlFor="description" className="block text-sm font-medium text-gray-700">
            Descripción *
          </label>
          <textarea
            id="description"
            name="description"
            value={formData.description}
            onChange={handleInputChange}
            required
            rows={4}
            className="w-full px-4 py-3 border border-gray-300 rounded-lg shadow-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition-all duration-200 resize-none"
            placeholder="Describe brevemente el contenido del sitio web"
          />
        </div>

        {/* Favicon Field */}
        <div className="space-y-2">
          <label htmlFor="faviconUrl" className="block text-sm font-medium text-gray-700">
            URL del favicon (opcional)
          </label>
          <input
            type="url"
            id="faviconUrl"
            name="faviconUrl"
            value={formData.faviconUrl}
            onChange={handleInputChange}
            className="w-full px-4 py-3 border border-gray-300 rounded-lg shadow-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition-all duration-200"
            placeholder="https://example.com/favicon.ico"
          />
        </div>

        {/* Action Buttons */}
        <div className="flex space-x-3 pt-4">
          <button
            type="submit"
            disabled={loading}
            className="flex-1 bg-blue-600 text-white px-6 py-3 rounded-lg hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2 disabled:opacity-50 disabled:cursor-not-allowed font-medium transition-colors"
          >
            {loading ? (
              <div className="flex items-center justify-center">
                <svg className="animate-spin -ml-1 mr-3 h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
                  <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"></circle>
                  <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                </svg>
                Creando...
              </div>
            ) : 'Crear Sitio Web'}
          </button>
          <button
            type="button"
            onClick={resetForm}
            className="px-6 py-3 border border-gray-300 text-gray-700 rounded-lg hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2 font-medium transition-colors"
          >
            Limpiar
          </button>
        </div>
      </form>

      {/* Response Messages */}
      {response && (
        <div className={`p-4 rounded-lg border ${
          response.isSuccess 
            ? 'bg-green-50 border-green-200' 
            : 'bg-red-50 border-red-200'
        }`}>
          <div className="flex">
            <div className="flex-shrink-0">
              {response.isSuccess ? (
                <svg className="h-5 w-5 text-green-400" viewBox="0 0 20 20" fill="currentColor">
                  <path fillRule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clipRule="evenodd" />
                </svg>
              ) : (
                <svg className="h-5 w-5 text-red-400" viewBox="0 0 20 20" fill="currentColor">
                  <path fillRule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z" clipRule="evenodd" />
                </svg>
              )}
            </div>
            <div className="ml-3">
              <h3 className={`text-sm font-medium ${
                response.isSuccess ? 'text-green-800' : 'text-red-800'
              }`}>
                {response.isSuccess ? '¡Sitio web creado exitosamente!' : 'Error al crear el sitio web'}
              </h3>
              {response.message && (
                <div className={`mt-1 text-sm ${
                  response.isSuccess ? 'text-green-700' : 'text-red-700'
                }`}>
                  <p>{response.message}</p>
                </div>
              )}
              {response.errors && response.errors.length > 0 && (
                <div className="mt-2 text-sm text-red-700">
                  <ul className="list-disc list-inside space-y-1">
                    {response.errors.map((error, index) => (
                      <li key={index}>{error}</li>
                    ))}
                  </ul>
                </div>
              )}
              {response.data && (
                <div className="mt-2 text-sm text-green-700">
                  <p><strong>ID:</strong> {response.data.id}</p>
                  <p><strong>URL:</strong> {response.data.url}</p>
                </div>
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
