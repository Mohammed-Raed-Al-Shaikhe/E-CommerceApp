import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { LoginRequest, RegisterRequest, AuthResponse } from '../models/auth.model';
import { ApiResponse } from '../models/api-response.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient); private router = inject(Router);
  currentUser = signal<AuthResponse | null>(this.stored());
  login(req: LoginRequest) { return this.http.post<ApiResponse<AuthResponse>>(`${environment.apiUrl}/auth/login`, req).pipe(tap(r => { if (r.success) { localStorage.setItem('ec_token', r.data.token); localStorage.setItem('ec_user', JSON.stringify(r.data)); this.currentUser.set(r.data); } })); }
  register(req: RegisterRequest) { return this.http.post<ApiResponse<AuthResponse>>(`${environment.apiUrl}/auth/register`, req); }
  logout() { localStorage.clear(); this.currentUser.set(null); this.router.navigate(['/']); }
  getToken() { return localStorage.getItem('ec_token'); }
  isLoggedIn() { return !!this.getToken(); }
  private stored(): AuthResponse | null { const s = localStorage.getItem('ec_user'); return s ? JSON.parse(s) : null; }
}
