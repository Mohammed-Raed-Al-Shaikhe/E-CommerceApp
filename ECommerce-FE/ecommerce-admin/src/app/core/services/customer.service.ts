import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Customer } from '../models/customer.model';

@Injectable({ providedIn: 'root' })
export class CustomerService {
  private http = inject(HttpClient); private api = `${environment.apiUrl}/customers`;
  getAll() { return this.http.get<ApiResponse<Customer[]>>(this.api); }
  getById(id: string) { return this.http.get<ApiResponse<Customer>>(`${this.api}/${id}`); }
  ban(id: string) { return this.http.post<ApiResponse<boolean>>(`${this.api}/${id}/ban`, {}); }
  activate(id: string) { return this.http.post<ApiResponse<boolean>>(`${this.api}/${id}/activate`, {}); }
}
