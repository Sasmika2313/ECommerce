import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';

import { Checkout } from './checkout';
import { Cart, CartService } from '../../../core/services/cart.service';
import { Order, OrderService } from '../../../core/services/order.service';

describe('Checkout', () => {
  let component: Checkout;
  let fixture: any;
  let cartService: any;
  let orderService: any;
  let router: Router;

  const mockCart: Cart = {
    cartId: 1,
    items: [
      {
        cartItemId: 1,
        productId: 10,
        productName: 'Laptop',
        unitPrice: 50000,
        quantity: 2,
        availableStock: 5,
        subtotal: 100000
      },
      {
        cartItemId: 2,
        productId: 11,
        productName: 'Mouse',
        unitPrice: 1500,
        quantity: 1,
        availableStock: 10,
        subtotal: 1500
      }
    ],
    total: 101500
  };

  const mockOrder: Order = {
    orderId: 55,
    userId: 1,
    orderDate: '2026-12-10T10:00:00Z',
    totalAmount: 101500,
    orderStatus: 'Confirmed',
    deliveryAddress: '123 Main Street, Bengaluru, Karnataka - 560001',
    items: [],
    payment: {
      paymentId: 1,
      orderId: 55,
      paymentMethod: 'Card',
      amount: 101500,
      paymentStatus: 'Completed'
    }
  };

  beforeEach(async () => {
    cartService = {
      getCart: vi.fn().mockReturnValue(of(mockCart))
    };

    orderService = {
      checkout: vi.fn().mockReturnValue(of(mockOrder))
    };

    await TestBed.configureTestingModule({
      imports: [Checkout],
      providers: [
        provideRouter([]),
        { provide: CartService, useValue: cartService },
        { provide: OrderService, useValue: orderService }
      ]
    }).compileComponents();

    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);

    fixture = TestBed.createComponent(Checkout);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create and populate order summary FormArray from cart', () => {
    expect(component).toBeTruthy();
    expect(component.itemsArray.length).toBe(2);
    expect(component.totalAmount).toBe(101500);
  });

  it('should validate required and custom validators on delivery address fields', () => {
    const address = component.deliveryAddressGroup;
    expect(address.invalid).toBe(true);

    address.get('street')?.setValue('   ');
    address.get('street')?.markAsTouched();
    expect(address.get('street')?.hasError('whitespace')).toBe(true);

    address.get('postalCode')?.setValue('12AB');
    address.get('postalCode')?.markAsTouched();
    expect(address.get('postalCode')?.hasError('invalidPostalCode')).toBe(true);

    address.setValue({
      street: '123 Main Street',
      city: 'Bengaluru',
      state: 'Karnataka',
      postalCode: '560001'
    });

    expect(address.valid).toBe(true);
    expect(component.checkoutForm.valid).toBe(true);
  });

  it('should not submit when form is invalid', () => {
    component.submitOrder();

    expect(orderService.checkout).not.toHaveBeenCalled();
    expect(component.deliveryAddressGroup.touched).toBe(true);
  });

  it('should submit order and navigate to confirmation on valid form', () => {
    component.deliveryAddressGroup.setValue({
      street: '123 Main Street',
      city: 'Bengaluru',
      state: 'Karnataka',
      postalCode: '560001'
    });
    component.checkoutForm.controls.paymentMethod.setValue('UPI');

    component.submitOrder();

    expect(orderService.checkout).toHaveBeenCalledWith({
      deliveryAddress: '123 Main Street, Bengaluru, Karnataka - 560001',
      paymentMethod: 'UPI'
    });
    expect(router.navigate).toHaveBeenCalledWith(['/order-confirmation', 55]);
  });

  it('should display error message when checkout fails', () => {
    orderService.checkout.mockReturnValue(
      throwError(() => ({ error: 'Insufficient stock.' }))
    );

    component.deliveryAddressGroup.setValue({
      street: '123 Main Street',
      city: 'Bengaluru',
      state: 'Karnataka',
      postalCode: '560001'
    });

    component.submitOrder();

    expect(component.errorMessage).toBe('Insufficient stock.');
    expect(component.isSubmitting).toBe(false);
  });
});

