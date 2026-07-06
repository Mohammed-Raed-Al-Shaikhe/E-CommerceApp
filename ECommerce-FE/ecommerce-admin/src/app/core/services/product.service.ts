import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Product, CreateProductRequest } from '../models/product.model';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private http = inject(HttpClient); private api = `${environment.apiUrl}/products`;
  getAll(categoryId?: number, brandId?: number, isAvailable?: boolean) { const p: any = {}; if (categoryId) p['categoryId'] = categoryId; if (brandId) p['brandId'] = brandId; if (isAvailable !== undefined) p['isAvailable'] = isAvailable; return this.http.get<ApiResponse<Product[]>>(this.api, { params: p }); }
  getById(id: number) { return this.http.get<ApiResponse<Product>>(`${this.api}/${id}`); }
  create(r: CreateProductRequest) { return this.http.post<ApiResponse<Product>>(this.api, r); }
  update(id: number, r: CreateProductRequest) { return this.http.put<ApiResponse<Product>>(`${this.api}/${id}`, r); }
  delete(id: number) { return this.http.delete<ApiResponse<boolean>>(`${this.api}/${id}`); }
}
