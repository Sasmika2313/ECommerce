
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [RouterLink],
  template: `
    <header class="app-header">
      <div class="header-inner">
        <a routerLink="/" class="brand">
          <span class="brand-icon">E</span>

          <span>
            <span class="brand-name">E-Commerce Store</span>
            <span class="brand-tagline">Everything you need, in one place</span>
          </span>
        </a>

        <span class="nav-user">Your everyday shopping destination</span>
      </div>
    </header>
  `
})
export class Header { }
