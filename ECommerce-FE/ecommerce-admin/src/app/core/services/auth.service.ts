import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { LoginRequest, AuthResponse } from '../models/auth.model';
import { ApiResponse } from '../models/api-response.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient); private router = inject(Router);
  currentUser = signal<AuthResponse | null>(this.stored());
  login(req: LoginRequest) { return this.http.post<ApiResponse<AuthResponse>>(`${environment.apiUrl}/auth/login`, req).pipe(tap(r => { if (r.success) { localStorage.setItem('ec_admin_token', r.data.token); localStorage.setItem('ec_admin_user', JSON.stringify(r.data)); this.currentUser.set(r.data); } })); }
  logout() { localStorage.removeItem('ec_admin_token'); localStorage.removeItem('ec_admin_user'); this.currentUser.set(null); this.router.navigate(['/auth/login']); }
  getToken() { return localStorage.getItem('ec_admin_token'); }
  isLoggedIn() { return !!this.getToken(); }
  isAdmin() { return this.currentUser()?.roles?.includes('Admin') ?? false; }
  private stored(): AuthResponse | null { const s = localStorage.getItem('ec_admin_user'); return s ? JSON.parse(s) : null; }
}
