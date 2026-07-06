import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Product, Review } from '../models/product.model';
import { Category } from '../models/category.model';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private http = inject(HttpClient); private api = `${environment.apiUrl}`;
  getCategories() { return this.http.get<ApiResponse<Category[]>>(`${this.api}/categories?isActive=true`); }
  getAll(categoryId?: number, brandId?: number) { const p: any = { isAvailable: true }; if (categoryId) p['categoryId'] = categoryId; if (brandId) p['brandId'] = brandId; return this.http.get<ApiResponse<Product[]>>(`${this.api}/products`, { params: p }); }
  getById(id: number) { return this.http.get<ApiResponse<Product>>(`${this.api}/products/${id}`); }
  search(keyword: string) { return this.http.get<ApiResponse<Product[]>>(`${this.api}/products/search?keyword=${keyword}`); }
  getRelated(id: number) { return this.http.get<ApiResponse<Product[]>>(`${this.api}/products/${id}/related`); }
  getReviews(id: number) { return this.http.get<ApiResponse<Review[]>>(`${this.api}/products/${id}/reviews`); }
  getByCategory(categoryId: number) { return this.http.get<ApiResponse<Product[]>>(`${this.api}/products/category/${categoryId}`); }
}
