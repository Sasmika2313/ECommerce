
import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import {
  Category,
  CategoryService
} from '../../../core/services/category.service';

import {
  Product,
  ProductCreate,
  ProductSearchParams,
  ProductService
} from '../../../core/services/product.service';

import { CartService } from '../../../core/services/cart.service';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-product-catalogue',
  standalone: true,
  imports: [FormsModule, CurrencyPipe, RouterLink],
  templateUrl: './product-catalogue.html',
  styleUrl: './product-catalogue.css'
})
export class ProductCatalogue implements OnInit {
  authService = inject(AuthService);

  products: Product[] = [];
  allProducts: Product[] = [];
  categories: Category[] = [];

  productName = '';
  description = '';
  price: number | null = null;
  stock: number | null = null;
  categoryId: number | null = null;
  isActive = true;

  selectedProductId: number | null = null;
  selectedProduct: Product | null = null;

  keyword = '';
  filterCategoryId: number | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;
  sortBy = 'productName';
  sortOrder = 'asc';

  pageNumber = 1;
  pageSize = 10;
  totalCount = 0;
  totalPages = 0;

  errorMessage = '';
  successMessage = '';
  isLoading = false;
  cartMessage = '';

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService,
    private cartService: CartService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadCategories();
    this.loadProducts();
  }

  isAdmin(): boolean {
    return this.authService.isAdmin();
  }

  isCustomer(): boolean {
    return this.authService.currentUser()?.role === 'Customer';
  }

  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: data => {
        this.categories = data.filter(category => category.isActive);
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Unable to load categories.';
        this.cdr.markForCheck();
      }
    });
  }

  loadProducts(): void {
    if (this.isAdmin()) {
      this.loadAllProductsForAdmin();
    } else {
      this.searchProducts();
    }
  }

  private loadAllProductsForAdmin(): void {
    this.isLoading = true;
    this.productService.getAll().subscribe({
      next: data => {
        this.allProducts = data;
        this.applyAdminFilters();
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Unable to load products. Check whether the API is running.';
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  searchProducts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    const params: ProductSearchParams = {
      keyword: this.keyword.trim() || undefined,
      categoryId: this.filterCategoryId ?? undefined,
      minPrice: this.minPrice ?? undefined,
      maxPrice: this.maxPrice ?? undefined,
      sortBy: this.sortBy,
      sortOrder: this.sortOrder,
      pageNumber: this.pageNumber,
      pageSize: this.pageSize
    };

    this.productService.search(params).subscribe({
      next: response => {
        this.products = response.items;
        this.totalCount = response.totalCount;
        this.pageNumber = response.pageNumber;
        this.pageSize = response.pageSize;
        this.totalPages = response.totalPages;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to search products.';
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  private applyAdminFilters(): void {
    let result = [...this.allProducts];

    const term = this.keyword.trim().toLowerCase();

    if (term) {
      result = result.filter(product =>
        product.productName.toLowerCase().includes(term) ||
        product.description.toLowerCase().includes(term) ||
        product.categoryName.toLowerCase().includes(term)
      );
    }

    if (this.filterCategoryId !== null) {
      result = result.filter(
        product => product.categoryId === this.filterCategoryId
      );
    }

    if (this.minPrice !== null) {
      result = result.filter(product => product.price >= this.minPrice!);
    }

    if (this.maxPrice !== null) {
      result = result.filter(product => product.price <= this.maxPrice!);
    }

    result.sort((a, b) => {
      const comparison = this.sortBy === 'price'
        ? a.price - b.price
        : a.productName.localeCompare(b.productName);

      return this.sortOrder === 'desc' ? -comparison : comparison;
    });

    this.totalCount = result.length;
    this.totalPages = Math.ceil(this.totalCount / this.pageSize);

    const start = (this.pageNumber - 1) * this.pageSize;
    this.products = result.slice(start, start + this.pageSize);
  }

  applyFilters(): void {
    this.pageNumber = 1;

    if (this.isAdmin()) {
      this.applyAdminFilters();
      this.cdr.markForCheck();
    } else {
      this.searchProducts();
    }
  }

  clearFilters(): void {
    this.keyword = '';
    this.filterCategoryId = null;
    this.minPrice = null;
    this.maxPrice = null;
    this.sortBy = 'productName';
    this.sortOrder = 'asc';
    this.pageNumber = 1;
    this.applyFilters();
  }

  changePage(page: number): void {
    if (page < 1 || page > this.totalPages) {
      return;
    }

    this.pageNumber = page;

    if (this.isAdmin()) {
      this.applyAdminFilters();
      this.cdr.markForCheck();
    } else {
      this.searchProducts();
    }
  }

  saveProduct(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.isAdmin()) {
      this.errorMessage = 'Only administrators can manage products.';
      return;
    }

    if (
      !this.productName.trim() ||
      this.price === null ||
      this.price <= 0 ||
      this.stock === null ||
      this.stock < 0 ||
      this.categoryId === null
    ) {
      this.errorMessage = 'Enter valid product details and select a category.';
      return;
    }

    const productData: ProductCreate = {
      productName: this.productName.trim(),
      description: this.description.trim(),
      price: this.price,
      stock: this.stock,
      categoryId: this.categoryId
    };

    if (this.selectedProductId !== null) {
      this.productService.update(this.selectedProductId, {
        ...productData,
        isActive: this.isActive
      }).subscribe({
        next: () => {
          this.successMessage = 'Product updated successfully.';
          this.resetForm();
          this.loadProducts();
          this.cdr.markForCheck();
        },
        error: error => {
          this.errorMessage =
            error.error?.message || 'Unable to update product.';
          this.cdr.markForCheck();
        }
      });
    } else {
      this.productService.create(productData).subscribe({
        next: () => {
          this.successMessage = 'Product added successfully.';
          this.resetForm();
          this.loadProducts();
          this.cdr.markForCheck();
        },
        error: error => {
          this.errorMessage =
            error.error?.message || 'Unable to add product.';
          this.cdr.markForCheck();
        }
      });
    }
  }

  editProduct(product: Product): void {
    if (!this.isAdmin()) {
      return;
    }

    this.selectedProductId = product.productId;
    this.productName = product.productName;
    this.description = product.description;
    this.price = product.price;
    this.stock = product.stock;
    this.categoryId = product.categoryId;
    this.isActive = product.isActive;
    this.selectedProduct = null;
    this.errorMessage = '';
    this.successMessage = '';
  }

  viewProduct(product: Product): void {
    this.selectedProduct = product;
  }

  addToCart(product: Product): void {
    this.cartMessage = '';

    if (!this.isCustomer()) {
      this.cartMessage = 'Please sign in with a customer account to use the cart.';
      return;
    }

    if (product.stock <= 0) {
      this.cartMessage = 'This product is out of stock.';
      return;
    }

    this.cartService.addItem(product.productId, 1).subscribe({
      next: () => {
        this.cartMessage = `${product.productName} added to your cart.`;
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

  resetForm(): void {
    this.selectedProductId = null;
    this.productName = '';
    this.description = '';
    this.price = null;
    this.stock = null;
    this.categoryId = null;
    this.isActive = true;
  }
}
