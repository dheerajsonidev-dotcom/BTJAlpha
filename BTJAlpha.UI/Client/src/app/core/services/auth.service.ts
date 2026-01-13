import { Injectable, signal } from '@angular/core';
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
  private api = environment.baseWebApiUrl;
  private baseUrl = `${this.api}/auth`;
  private readonly TOKEN_KEY = 'token';

  // Use Signals for modern state management
  currentUser = signal<any | null>(this.getUserFromStorage());

  constructor(private http: HttpClient, private router: Router) {}

  register(userData: any) {
    return this.http.post<any>(`${this.baseUrl}/register`, userData);
  }

  login(model: any) {
    debugger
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

  isLoggedIn(): boolean {
    return !!localStorage.getItem(this.TOKEN_KEY);
  }

  // Get current role safely
  getRole(): string {
    return this.currentUser()?.role || '';
  }

  private decodeUser(token: string) {
    try {
      // Decode JWT payload safely
      const payload = JSON.parse(atob(token.split('.')[1]));

      // Map Identity Claims to your Model
      // Microsoft Identity usually sends role as: "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
      // or simply "role". We normalize it here.
      const user = {
        ...payload,
        role:
          payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'],
      };

      this.currentUser.set(user);
    } catch (e) {
      this.currentUser.set(null);
    }
  }

  private getUserFromStorage(): UserModel | null {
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
        phone: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/mobilephone'],
        role:
          payload.role || payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'],
      };
    } catch (error) {
      return null;
    }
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
