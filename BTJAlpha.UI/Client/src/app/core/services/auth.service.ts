import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import {
  AuthResponse,
  AuthUser,
  LoginRequest,
  RegisterRequest,
  UserModel,
} from '../models/user.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  private api = environment.baseWebApiUrl;
  private baseUrl = `${this.api}/auth`;
  private readonly TOKEN_KEY = 'token';

  // 1. Initialize Signal to NULL (Do not call function here)
  currentUser = signal<UserModel | null>(null);

  constructor() {
    // 2. Load from storage only when the class is created in the browser
    if (typeof window !== 'undefined' && window.localStorage) {
      this.currentUser.set(this.getUserFromStorage());
    }
  }

  login(model: any) {
    return this.http.post<any>(`${this.baseUrl}/login`, model).pipe(
      tap((res: any) => {
        if (res.succeeded) {
          localStorage.setItem(this.TOKEN_KEY, res.data.token);
          this.decodeUser(res.data.token);
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    this.currentUser.set(null);
    this.router.navigate(['/auth/login']);
  }

  private decodeUser(token: string) {
    try {
      // Decode JWT payload safely (CSR environment)
      const payload = JSON.parse(atob(token.split('.')[1]));

      const user = {
        id:
          payload.sub ||
          payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'],
        name: payload.name || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'],
        email:
          payload.email ||
          payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'],
        role:
          payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'],
      } as UserModel;

      this.currentUser.set(user);
    } catch (e) {
      this.currentUser.set(null);
    }
  }

  private getUserFromStorage(): UserModel | null {
    if (typeof window === 'undefined') return null;

    const token = localStorage.getItem(this.TOKEN_KEY);
    if (!token) return null;

    try {
      const payload: any = JSON.parse(atob(token.split('.')[1]));
      return {
        id:
          payload.sub ||
          payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'],
        name: payload.name || payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'],
        email:
          payload.email ||
          payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'],
        role:
          payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'],
      };
    } catch (error) {
      return null;
    }
  }

  getRole(): string {
    return this.currentUser()?.role || '';
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem(this.TOKEN_KEY);
  }

  hasRole(roles: string[]): boolean {
    return roles.includes(this.getRole());
  }
  forgotPassword(email: string) {
    return this.http.post('/api/auth/forgot-password', { email });
  }

  verifyOtp(email: string, otp: string) {
    return this.http.post('/auth/verify-otp', { email, otp });
  }

  resetPassword(token: string, password: string) {
    return this.http.post('/api/auth/reset-password', {
      token,
      password,
    });
  }
}
