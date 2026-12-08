
import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { TokenService } from './token.service';

export interface AuthUser {
  userId: number;
  name: string;
  email: string;
  role: string;
}

export interface AuthResponse extends AuthUser {
  token: string;
  expiresAt: string;
}

export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiUrl = 'http://localhost:5139/api/auth';
  private readonly userKey = 'ecommerce_user';

  private readonly userSignal = signal<AuthUser | null>(this.loadUser());
  readonly currentUser = this.userSignal.asReadonly();

  constructor(
    private http: HttpClient,
    private tokenService: TokenService
  ) { }

  private getStorage(): Storage | null {
    try {
      return globalThis.localStorage ?? null;
    } catch {
      return null;
    }
  }

  register(data: RegisterRequest): Observable<unknown> {
    return this.http.post(`${this.apiUrl}/register`, data);
  }

  login(data: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, data).pipe(
      tap(response => {
        this.tokenService.setToken(response.token);

        const user: AuthUser = {
          userId: response.userId,
          name: response.name,
          email: response.email,
          role: response.role
        };

        this.getStorage()?.setItem(this.userKey, JSON.stringify(user));
        this.userSignal.set(user);
      })
    );
  }

  logout(): void {
    this.tokenService.removeToken();
    this.getStorage()?.removeItem(this.userKey);
    this.userSignal.set(null);
  }

  isAuthenticated(): boolean {
    return !!this.tokenService.getToken() && !!this.userSignal();
  }

  isAdmin(): boolean {
    return this.userSignal()?.role === 'Admin';
  }

  private loadUser(): AuthUser | null {
    const storage = this.getStorage();

    if (!storage) {
      return null;
    }

    const storedUser = storage.getItem(this.userKey);

    if (!storedUser) {
      return null;
    }

    try {
      return JSON.parse(storedUser) as AuthUser;
    } catch {
      storage.removeItem(this.userKey);
      return null;
    }
  }
}
