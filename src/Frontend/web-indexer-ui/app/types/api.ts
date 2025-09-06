// API Response Types
export interface SearchResponse {
  query: string;
  results: WebsiteDocument[];
  pagination: PaginationInfo;
}

export interface WebsiteDocument {
  id: string;
  url: string;
  title: string;
  description: string;
  favicon_url: string;
  page_count: number;
  created_at: number;
  created_by: string;
}

export interface PaginationInfo {
  page: number;
  perPage: number;
  total: number;
  totalPages: number;
}

export interface StatsResponse {
  totalDocuments: number;
  lastUpdated: string;
}

export interface CreateWebsiteRequest {
  url: string;
  title: string;
  description: string;
  faviconUrl: string;
}

export interface WebsiteInfo {
  url: string;
  title: string;
  description: string;
  faviconUrl: string;
  pageCount: number;
  id: string;
}

export interface ApiResponse<T> {
  isSuccess: boolean;
  data: T | null;
  message: string;
  errors: string[];
  timestamp: string;
}

export interface SearchRequest {
  query: string;
  page?: number;
  perPage?: number;
}
