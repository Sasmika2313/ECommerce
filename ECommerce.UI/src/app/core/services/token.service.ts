
import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class TokenService {
  private readonly tokenKey = 'ecommerce_token';

  private getStorage(): Storage | null {
    try {
      return globalThis.localStorage ?? null;
    } catch {
      return null;
    }
  }

  getToken(): string | null {
    return this.getStorage()?.getItem(this.tokenKey) ?? null;
  }

  setToken(token: string): void {
    this.getStorage()?.setItem(this.tokenKey, token);
  }

  removeToken(): void {
    this.getStorage()?.removeItem(this.tokenKey);
  }
}
