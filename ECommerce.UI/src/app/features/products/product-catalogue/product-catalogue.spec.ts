
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';

import { ProductCatalogue } from './product-catalogue';
import { ProductService } from '../../../core/services/product.service';
import { CategoryService } from '../../../core/services/category.service';
import { CartService } from '../../../core/services/cart.service';
import { AuthService } from '../../../core/services/auth.service';

describe('ProductCatalogue', () => {
  let component: ProductCatalogue;
  let fixture: any;
  let productService: any;
  let categoryService: any;
  let cartService: any;
  let authService: any;

  const mockCategories = [
    {
      categoryId: 1,
      categoryName: 'Electronics',
      description: 'Electronic products',
      isActive: true
    }
  ];

  const mockProducts = [
    {
      productId: 1,
      productName: 'Laptop',
      description: 'Gaming laptop',
      price: 50000,
      stock: 10,
      isActive: true,
      categoryId: 1,
      categoryName: 'Electronics'
    }
  ];

  beforeEach(async () => {
    productService = {
      getAll: vi.fn().mockReturnValue(of(mockProducts)),
      search: vi.fn(),
      create: vi.fn(),
      update: vi.fn()
    };

    categoryService = {
      getAll: vi.fn().mockReturnValue(of(mockCategories))
    };

    cartService = {
      addItem: vi.fn().mockReturnValue(of({}))
    };

    authService = {
      isAdmin: vi.fn().mockReturnValue(true),
      isAuthenticated: vi.fn().mockReturnValue(true),
      currentUser: vi.fn().mockReturnValue({
        userId: 1,
        name: 'Admin',
        email: 'admin@example.com',
        role: 'Admin'
      })
    };

    await TestBed.configureTestingModule({
      imports: [ProductCatalogue],
      providers: [
        provideRouter([]),
        { provide: ProductService, useValue: productService },
        { provide: CategoryService, useValue: categoryService },
        { provide: CartService, useValue: cartService },
        { provide: AuthService, useValue: authService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductCatalogue);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load products and categories when initialized', () => {
    expect(productService.getAll).toHaveBeenCalled();
    expect(categoryService.getAll).toHaveBeenCalled();
    expect(component.products).toEqual(mockProducts);
    expect(component.categories).toEqual(mockCategories);
  });

  it('should add a product', () => {
    productService.create.mockReturnValue(of(mockProducts[0]));

    component.productName = 'Mouse';
    component.description = 'Wireless mouse';
    component.price = 599;
    component.stock = 20;
    component.categoryId = 1;

    component.saveProduct();

    expect(productService.create).toHaveBeenCalledWith({
      productName: 'Mouse',
      description: 'Wireless mouse',
      price: 599,
      stock: 20,
      categoryId: 1
    });

    expect(component.successMessage).toBe('Product added successfully.');
  });

  it('should reject invalid product details', () => {
    component.productName = '';
    component.price = 500;
    component.stock = 10;
    component.categoryId = 1;

    component.saveProduct();

    expect(component.errorMessage).toBe(
      'Enter valid product details and select a category.'
    );
    expect(productService.create).not.toHaveBeenCalled();
  });

  it('should edit an existing product', () => {
    component.editProduct(mockProducts[0]);

    expect(component.selectedProductId).toBe(1);
    expect(component.productName).toBe('Laptop');
    expect(component.price).toBe(50000);
    expect(component.stock).toBe(10);
    expect(component.categoryId).toBe(1);
  });

  it('should update a product', () => {
    productService.update.mockReturnValue(of(mockProducts[0]));

    component.editProduct(mockProducts[0]);
    component.productName = 'Updated Laptop';

    component.saveProduct();

    expect(productService.update).toHaveBeenCalledWith(1, {
      productName: 'Updated Laptop',
      description: 'Gaming laptop',
      price: 50000,
      stock: 10,
      categoryId: 1,
      isActive: true
    });

    expect(component.successMessage).toBe('Product updated successfully.');
  });

  it('should display product details when selected', () => {
    component.viewProduct(mockProducts[0]);
    fixture.detectChanges();

    expect(component.selectedProduct).toEqual(mockProducts[0]);
    expect(fixture.nativeElement.textContent).toContain('Gaming laptop');
  });

  it('should add a product to the customer cart', () => {
    authService.currentUser.mockReturnValue({
      userId: 2,
      name: 'Customer',
      email: 'customer@example.com',
      role: 'Customer'
    });

    component.addToCart(mockProducts[0]);

    expect(cartService.addItem).toHaveBeenCalledWith(1, 1);
    expect(component.cartMessage).toContain('added to your cart');
  });
});
