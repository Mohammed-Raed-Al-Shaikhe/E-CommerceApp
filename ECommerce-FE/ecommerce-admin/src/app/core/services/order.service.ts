import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Order, OrderStatus } from '../models/order.model';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private http = inject(HttpClient); private api = `${environment.apiUrl}/orders`;
  getAll() { return this.http.get<ApiResponse<Order[]>>(this.api); }
  getById(id: number) { return this.http.get<ApiResponse<Order>>(`${this.api}/${id}`); }
  updateStatus(id: number, status: OrderStatus) { return this.http.patch<ApiResponse<Order>>(`${this.api}/${id}/status`, status); }
  removeItem(orderId: number, productId: number) { return this.http.delete<ApiResponse<boolean>>(`${this.api}/${orderId}/items/${productId}`); }
  cancel(id: number) { return this.http.post<ApiResponse<boolean>>(`${this.api}/${id}/cancel`, {}); }
}
