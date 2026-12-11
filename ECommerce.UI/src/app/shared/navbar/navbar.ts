
import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  template: `
    <nav class="main-nav">
      <div class="nav-inner">

        <a routerLink="/"
           routerLinkActive="active"
           [routerLinkActiveOptions]="{ exact: true }"
           class="nav-link">
          Home
        </a>

        @if (authService.isAuthenticated()) {

          <a routerLink="/categories"
             routerLinkActive="active"
             class="nav-link">
            Categories
          </a>

          <a routerLink="/products"
             routerLinkActive="active"
             class="nav-link">
            Products
          </a>

          @if (authService.isAdmin()) {
            <a routerLink="/admin/dashboard"
               routerLinkActive="active"
               class="nav-link">
              Dashboard
            </a>

            <a routerLink="/admin/inventory"
               routerLinkActive="active"
               class="nav-link">
              Inventory
            </a>
          }

          @if (authService.currentUser()?.role === 'Customer') {
            <a routerLink="/cart"
               routerLinkActive="active"
               class="nav-link">
              Cart
            </a>

            <a routerLink="/orders"
               routerLinkActive="active"
               class="nav-link">
              My Orders
            </a>
          }

          <span class="nav-spacer"></span>

          <span class="nav-user">
            {{ authService.currentUser()?.name }}
          </span>

          <span class="nav-role">
            {{ authService.currentUser()?.role }}
          </span>

          <button type="button"
                  class="nav-logout"
                  (click)="logout()">
            Logout
          </button>

        } @else {

          <span class="nav-spacer"></span>

          <a routerLink="/login"
             routerLinkActive="active"
             class="nav-link">
            Login
          </a>

          <a routerLink="/register" class="btn btn-primary">
            Register
          </a>

        }

      </div>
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
