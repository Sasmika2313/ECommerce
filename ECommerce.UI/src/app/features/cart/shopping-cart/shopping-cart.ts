
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';

import {
  Cart,
  CartItem,
  CartService
} from '../../../core/services/cart.service';

@Component({
  selector: 'app-shopping-cart',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './shopping-cart.html',
  styleUrl: './shopping-cart.css'
})
export class ShoppingCart implements OnInit {
  cart: Cart | null = null;
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private cartService: CartService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.cartService.getCart().subscribe({
      next: cart => {
        this.cart = cart;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Unable to load your cart. Please sign in again.';
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  updateQuantity(item: CartItem, quantity: number): void {
    if (!Number.isInteger(quantity) || quantity < 1) {
      this.errorMessage = 'Quantity must be at least 1.';
      return;
    }

    if (quantity > item.availableStock) {
      this.errorMessage =
        `Only ${item.availableStock} item(s) are available in stock.`;
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.updateItem(item.cartItemId, quantity).subscribe({
      next: cart => {
        this.cart = cart;
        this.successMessage = 'Cart updated successfully.';
        this.cdr.markForCheck();
      },
      error: error => {
        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Unable to update cart item.';
        this.cdr.markForCheck();
      }
    });
  }

  removeItem(item: CartItem): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.removeItem(item.cartItemId).subscribe({
      next: cart => {
        this.cart = cart;
        this.successMessage = 'Item removed from cart.';
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Unable to remove this item.';
        this.cdr.markForCheck();
      }
    });
  }
}
