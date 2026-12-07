
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink],
  template: `
    <nav class="p-3">
      <a routerLink="/">Home</a>
      |
      <a routerLink="/categories">Categories</a>
      |
      <a routerLink="/products">Products</a>
    </nav>
  `
})
export class Navbar { }
