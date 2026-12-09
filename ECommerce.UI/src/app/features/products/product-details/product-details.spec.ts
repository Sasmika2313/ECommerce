
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';

import { ProductDetails } from './product-details';
import { ProductService } from '../../../core/services/product.service';
import { CartService } from '../../../core/services/cart.service';
import { AuthService } from '../../../core/services/auth.service';

describe('ProductDetails', () => {
  let component: ProductDetails;
  let fixture: any;
  let productService: any;
  let cartService: any;
  let authService: any;

  const mockProduct = {
    productId: 1,
    productName: 'Laptop',
    description: 'Gaming laptop',
    price: 50000,
    stock: 10,
    isActive: true,
    categoryId: 1,
    categoryName: 'Electronics'
  };

  beforeEach(async () => {
    productService = {
      getById: vi.fn().mockReturnValue(of(mockProduct))
    };

    cartService = {
      addItem: vi.fn().mockReturnValue(of({}))
    };

    authService = {
      currentUser: vi.fn().mockReturnValue({
        userId: 2,
        name: 'Customer',
        email: 'customer@example.com',
        role: 'Customer'
      })
    };

    await TestBed.configureTestingModule({
      imports: [ProductDetails],
      providers: [
        { provide: ProductService, useValue: productService },
        { provide: CartService, useValue: cartService },
        { provide: AuthService, useValue: authService },
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: {
              paramMap: convertToParamMap({ id: '1' })
            }
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductDetails);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load the product using the route ID', () => {
    expect(productService.getById).toHaveBeenCalledWith(1);
    expect(component.product).toEqual(mockProduct);
  });

  it('should add the selected quantity to the cart', () => {
    component.quantity = 2;
    component.addToCart();

    expect(cartService.addItem).toHaveBeenCalledWith(1, 2);
    expect(component.cartMessage).toBe('Product added to your cart.');
  });

  it('should reject a quantity greater than stock', () => {
    component.quantity = 11;
    component.addToCart();

    expect(cartService.addItem).not.toHaveBeenCalled();
    expect(component.cartMessage).toContain('valid quantity');
  });
});
