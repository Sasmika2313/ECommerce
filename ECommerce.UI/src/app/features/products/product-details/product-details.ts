
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { Product, ProductService } from '../../../core/services/product.service';
import { CartService } from '../../../core/services/cart.service';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-product-details',
  standalone: true,
  imports: [CurrencyPipe, RouterLink, FormsModule],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css'
})
export class ProductDetails implements OnInit {
  product: Product | null = null;
  isLoading = false;
  errorMessage = '';
  cartMessage = '';
  quantity = 1;

  constructor(
    private route: ActivatedRoute,
    private productService: ProductService,
    private cartService: CartService,
    private authService: AuthService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(id) || id <= 0) {
      this.errorMessage = 'Invalid product ID.';
      return;
    }

    this.loadProduct(id);
  }

  isCustomer(): boolean {
    return this.authService.currentUser()?.role === 'Customer';
  }

  loadProduct(id: number): void {
    this.isLoading = true;

    this.productService.getById(id).subscribe({
      next: product => {
        this.product = product;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Unable to load this product.';
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  addToCart(): void {
    if (!this.product || !this.isCustomer()) {
      this.cartMessage = 'Please sign in with a customer account to use the cart.';
      return;
    }

    if (
      !Number.isInteger(this.quantity) ||
      this.quantity < 1 ||
      this.quantity > this.product.stock
    ) {
      this.cartMessage = 'Enter a valid quantity within the available stock.';
      return;
    }

    this.cartService.addItem(this.product.productId, this.quantity).subscribe({
      next: () => {
        this.cartMessage = 'Product added to your cart.';
        this.cdr.markForCheck();
      },
      error: error => {
        this.cartMessage =
          typeof error.error === 'string'
            ? error.error
            : 'Unable to add this product to your cart.';
        this.cdr.markForCheck();
      }
    });
  }
}
