import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Category, CreateCategoryRequest } from '../models/category.model';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private http = inject(HttpClient); private api = `${environment.apiUrl}/categories`;
  getAll(isActive?: boolean) { const p: any = {}; if (isActive !== undefined) p['isActive'] = isActive; return this.http.get<ApiResponse<Category[]>>(this.api, { params: p }); }
  create(r: CreateCategoryRequest) { return this.http.post<ApiResponse<Category>>(this.api, r); }
  update(id: number, r: CreateCategoryRequest) { return this.http.put<ApiResponse<Category>>(`${this.api}/${id}`, r); }
  delete(id: number) { return this.http.delete<ApiResponse<boolean>>(`${this.api}/${id}`); }
}
