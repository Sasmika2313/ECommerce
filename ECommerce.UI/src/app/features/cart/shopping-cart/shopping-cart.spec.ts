
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';

import { ShoppingCart } from './shopping-cart';
import { CartService, Cart } from '../../../core/services/cart.service';

describe('ShoppingCart', () => {
  let component: ShoppingCart;
  let fixture: any;
  let cartService: any;

  const mockCart: Cart = {
    cartId: 1,
    items: [
      {
        cartItemId: 1,
        productId: 10,
        productName: 'Laptop',
        unitPrice: 50000,
        quantity: 2,
        availableStock: 10,
        subtotal: 100000
      }
    ],
    total: 100000
  };

  beforeEach(async () => {
    cartService = {
      getCart: vi.fn().mockReturnValue(of(mockCart)),
      updateItem: vi.fn().mockReturnValue(of(mockCart)),
      removeItem: vi.fn().mockReturnValue(of({
        cartId: 1,
        items: [],
        total: 0
      }))
    };

    await TestBed.configureTestingModule({
      imports: [ShoppingCart],
      providers: [
        provideRouter([]),
        { provide: CartService, useValue: cartService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ShoppingCart);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load the cart on initialization', () => {
    expect(cartService.getCart).toHaveBeenCalled();
    expect(component.cart).toEqual(mockCart);
  });

  it('should update item quantity', () => {
    component.updateQuantity(mockCart.items[0], 3);

    expect(cartService.updateItem).toHaveBeenCalledWith(1, 3);
    expect(component.cart).toEqual(mockCart);
  });

  it('should reject a quantity greater than available stock', () => {
    component.updateQuantity(mockCart.items[0], 11);

    expect(cartService.updateItem).not.toHaveBeenCalled();
    expect(component.errorMessage).toContain('available in stock');
  });

  it('should remove an item', () => {
    component.removeItem(mockCart.items[0]);

    expect(cartService.removeItem).toHaveBeenCalledWith(1);
    expect(component.cart?.items.length).toBe(0);
  });
});
