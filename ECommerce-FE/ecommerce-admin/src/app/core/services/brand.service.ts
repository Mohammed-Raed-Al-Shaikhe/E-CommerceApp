import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Brand, CreateBrandRequest } from '../models/brand.model';

@Injectable({ providedIn: 'root' })
export class BrandService {
  private http = inject(HttpClient); private api = `${environment.apiUrl}/brands`;
  getAll(isActive?: boolean) { const p: any = {}; if (isActive !== undefined) p['isActive'] = isActive; return this.http.get<ApiResponse<Brand[]>>(this.api, { params: p }); }
  create(r: CreateBrandRequest) { return this.http.post<ApiResponse<Brand>>(this.api, r); }
  update(id: number, r: CreateBrandRequest) { return this.http.put<ApiResponse<Brand>>(`${this.api}/${id}`, r); }
  delete(id: number) { return this.http.delete<ApiResponse<boolean>>(`${this.api}/${id}`); }
}
