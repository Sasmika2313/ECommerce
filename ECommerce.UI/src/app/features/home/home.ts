
import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { Product, ProductService } from '../../core/services/product.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CurrencyPipe],
  template: `
    <section class="hero">
      <div class="hero-content">
        <span class="hero-label">Welcome to our store</span>

        <h1>Find what you need. Love what you buy.</h1>

        <p>
          Explore our collection of products, discover great choices
          and enjoy a simple shopping experience.
        </p>

        <a href="#featured-products" class="btn btn-primary"
           style="background: white; color: #2444b5; margin-top: 15px;">
          Shop Now →
        </a>
      </div>

      <div class="hero-art">
        <div class="hero-circle">🛍️</div>
        <div class="hero-float">✨ Shop something great</div>
      </div>
    </section>

    <section id="featured-products">
      <div class="section-heading">
        <div>
          <h2>Our Products</h2>
          <div class="section-subtitle">
            Browse the products available in our store.
          </div>
        </div>

        <input
          class="form-control home-search"
          type="search"
          placeholder="Search products..."
          [value]="searchTerm"
          (input)="updateSearch($event)"
        />
      </div>

      @if (isLoading) {
        <p class="loading-text">Loading products...</p>
      } @else if (errorMessage) {
        <div class="alert alert-danger">{{ errorMessage }}</div>
      } @else if (filteredProducts.length === 0) {
        <div class="empty-state">
          <h3>No products found</h3>
          <p>Try another search term or check back later.</p>
        </div>
      } @else {
        <div class="product-grid">
          @for (product of filteredProducts; track product.productId) {
            <article class="store-product">
              <div class="product-art">🛒</div>

              <div class="product-info">
                <span class="product-category">
                  {{ product.categoryName || 'General' }}
                </span>

                <h3>{{ product.productName }}</h3>

                <p class="product-description">
                  {{ product.description || 'Explore this product from our store.' }}
                </p>

                <div class="product-bottom">
                  <span class="product-price">
                    {{ product.price | currency:'INR':'symbol':'1.0-2' }}
                  </span>

                  <span
                    class="stock-label"
                    [class.stock-out]="product.stock <= 0">
                    {{ product.stock > 0 ? 'In stock' : 'Out of stock' }}
                  </span>
                </div>
              </div>
            </article>
          }
        </div>
      }
    </section>
  `
})
export class Home implements OnInit {
  private productService = inject(ProductService);
  private cdr = inject(ChangeDetectorRef);

  products: Product[] = [];
  searchTerm = '';
  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadProducts();
  }

  get filteredProducts(): Product[] {
    const term = this.searchTerm.trim().toLowerCase();

    if (!term) {
      return this.products;
    }

    return this.products.filter(product =>
      product.productName.toLowerCase().includes(term) ||
      (product.categoryName ?? '').toLowerCase().includes(term)
    );
  }

  loadProducts(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.cdr.markForCheck();

    this.productService.getAll().subscribe({
      next: products => {
        this.products = products;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: err => {
        this.errorMessage =
          err?.status === 401
            ? 'Please sign in to view products.'
            : 'Unable to load products. Please check that the API is running.';
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  updateSearch(event: Event): void {
    this.searchTerm = (event.target as HTMLInputElement).value;
  }
}
