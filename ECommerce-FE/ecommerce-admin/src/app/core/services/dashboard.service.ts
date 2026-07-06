import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { SalesDashboard, ProductsDashboard } from '../models/dashboard.model';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private http = inject(HttpClient); private api = `${environment.apiUrl}/dashboard`;
  getSales() { return this.http.get<ApiResponse<SalesDashboard>>(`${this.api}/sales`); }
  getProducts(productId?: number) { const p: any = {}; if (productId) p['productId'] = productId; return this.http.get<ApiResponse<ProductsDashboard>>(`${this.api}/products`, { params: p }); }
}
