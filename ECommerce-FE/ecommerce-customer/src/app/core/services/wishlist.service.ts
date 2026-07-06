import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Product } from '../models/product.model';

@Injectable({ providedIn: 'root' })
export class WishlistService {
  private http = inject(HttpClient); private api = `${environment.apiUrl}/wishlist`;
  wishlistIds = signal<Set<number>>(new Set());
  get() { return this.http.get<ApiResponse<Product[]>>(this.api); }
  toggle(productId: number) { return this.http.post<ApiResponse<boolean>>(`${this.api}/${productId}/toggle`, {}); }
}
