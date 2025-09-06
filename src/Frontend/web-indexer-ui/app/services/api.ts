import { SearchResponse, StatsResponse, CreateWebsiteRequest, ApiResponse, WebsiteInfo, SearchRequest } from '../types/api';

const API_BASE_URL = 'http://localhost:5106';

class ApiService {
  private async request<T>(
    endpoint: string,
    options: RequestInit = {}
  ): Promise<T> {
    const url = `${API_BASE_URL}${endpoint}`;
    
    const response = await fetch(url, {
      headers: {
        'Content-Type': 'application/json',
        'Accept': 'application/json',
        ...options.headers,
      },
      ...options,
    });

    if (!response.ok) {
      const errorText = await response.text();
      throw new Error(`HTTP ${response.status}: ${errorText}`);
    }

    return response.json();
  }

  async searchWebsites(request: SearchRequest): Promise<SearchResponse> {
    const params = new URLSearchParams({
      query: request.query,
      page: request.page?.toString() || '1',
      perPage: request.perPage?.toString() || '10',
    });

    return this.request<SearchResponse>(`/api/search?${params}`);
  }

  async getSearchStats(): Promise<StatsResponse> {
    return this.request<StatsResponse>('/api/search/stats');
  }

  async createWebsite(website: CreateWebsiteRequest): Promise<ApiResponse<WebsiteInfo>> {
    return this.request<ApiResponse<WebsiteInfo>>('/websites', {
      method: 'POST',
      body: JSON.stringify(website),
    });
  }

  async getGatewayInfo(): Promise<any> {
    return this.request('/');
  }

  async getHealth(): Promise<any> {
    return this.request('/health');
  }
}

export const apiService = new ApiService();
