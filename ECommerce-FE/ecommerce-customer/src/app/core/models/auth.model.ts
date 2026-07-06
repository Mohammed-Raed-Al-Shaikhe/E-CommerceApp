export interface RegisterRequest { firstName: string; lastName: string; email: string; phoneNumber: string; password: string; }
export interface LoginRequest { email: string; password: string; }
export interface AuthResponse { token: string; expiresAt: string; userId: string; email: string; fullName: string; roles: string[]; }
