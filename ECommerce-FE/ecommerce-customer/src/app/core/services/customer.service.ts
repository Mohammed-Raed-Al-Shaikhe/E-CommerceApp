import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';

@Injectable({ providedIn: 'root' })
export class CustomerService {
  private http = inject(HttpClient); private api = `${environment.apiUrl}/customers`;
  updateProfile(data: any) { return this.http.put<ApiResponse<any>>(`${this.api}/profile`, data); }
  addAddress(data: any) { return this.http.post<ApiResponse<any>>(`${this.api}/addresses`, data); }
  deleteAddress(id: number) { return this.http.delete<ApiResponse<boolean>>(`${this.api}/addresses/${id}`); }
}
