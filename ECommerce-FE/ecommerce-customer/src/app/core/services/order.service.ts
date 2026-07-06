import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Order } from '../models/order.model';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private http = inject(HttpClient); private api = `${environment.apiUrl}/orders`;
  getMyOrders() { return this.http.get<ApiResponse<Order[]>>(`${this.api}/my-orders`); }
  place(payload: any) { return this.http.post<ApiResponse<Order>>(this.api, payload); }
}
