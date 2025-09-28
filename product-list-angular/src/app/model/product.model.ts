export interface Product {
  id: number;
  code: string;
  createdAt: string;
  updatedAt?: string;
}

export interface CreateProductRequest {
  code: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
}

export interface CheckCodeResponse {
  exists: boolean;
  code: string;
}
