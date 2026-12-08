
import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Category, CategoryService } from '../../../core/services/category.service';
import {
  Product,
  ProductCreate,
  ProductService
} from '../../../core/services/product.service';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-product-catalogue',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './product-catalogue.html',
  styleUrl: './product-catalogue.css'
})
export class ProductCatalogue implements OnInit {
  authService = inject(AuthService);

  products: Product[] = [];
  categories: Category[] = [];

  productName = '';
  description = '';
  price: number | null = null;
  stock: number | null = null;
  categoryId: number | null = null;
  isActive = true;

  selectedProductId: number | null = null;
  selectedProduct: Product | null = null;

  errorMessage = '';
  successMessage = '';
  isLoading = false;

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadCategories();
    this.loadProducts();
  }

  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: (data) => {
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
    this.isLoading = true;
    this.cdr.markForCheck();

    this.productService.getAll().subscribe({
      next: (data) => {
        this.products = data;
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

  saveProduct(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.authService.isAdmin()) {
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
        error: (error) => {
          this.errorMessage = error.error?.message || 'Unable to update product.';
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
        error: (error) => {
          this.errorMessage = error.error?.message || 'Unable to add product.';
          this.cdr.markForCheck();
        }
      });
    }
  }

  editProduct(product: Product): void {
    if (!this.authService.isAdmin()) return;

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
