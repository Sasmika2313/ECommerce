
import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink],
  template: `
    <nav class="p-3">
      <a routerLink="/">Home</a>

      @if (authService.isAuthenticated()) {
        | <a routerLink="/categories">Categories</a>
        | <a routerLink="/products">Products</a>
        | <span>{{ authService.currentUser()?.name }}</span>
        <span>({{ authService.currentUser()?.role }})</span>
        | <button
            type="button"
            class="btn btn-link p-0"
            (click)="logout()">
            Logout
          </button>
      } @else {
        | <a routerLink="/login">Login</a>
        | <a routerLink="/register">Register</a>
      }
    </nav>
  `
})
export class Navbar {
  authService = inject(AuthService);
  private router = inject(Router);

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
