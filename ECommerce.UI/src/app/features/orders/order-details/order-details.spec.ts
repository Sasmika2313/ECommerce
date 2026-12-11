import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';

import { OrderDetails } from './order-details';
import { Order, OrderService } from '../../../core/services/order.service';

describe('OrderDetails', () => {
  let component: OrderDetails;
  let fixture: any;
  let orderService: any;

  const mockOrder: Order = {
    orderId: 55,
    userId: 1,
    orderDate: '2026-12-10T10:00:00Z',
    totalAmount: 50000,
    orderStatus: 'Confirmed',
    deliveryAddress: '123 Main Street, Bengaluru',
    items: [
      {
        orderItemId: 1,
        productId: 10,
        productName: 'Laptop',
        quantity: 1,
        unitPrice: 50000,
        subtotal: 50000
      }
    ],
    payment: {
      paymentId: 1,
      orderId: 55,
      paymentMethod: 'Card',
      amount: 50000,
      paymentStatus: 'Completed'
    }
  };

  beforeEach(async () => {
    orderService = {
      getOrderById: vi.fn().mockReturnValue(of(mockOrder)),
      cancelOrder: vi.fn().mockReturnValue(
        of({ ...mockOrder, orderStatus: 'Cancelled' })
      )
    };

    await TestBed.configureTestingModule({
      imports: [OrderDetails],
      providers: [
        provideRouter([]),
        { provide: OrderService, useValue: orderService },
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: { paramMap: { get: () => '55' } }
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(OrderDetails);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should load order details and allow cancellation for Confirmed order', () => {
    expect(component).toBeTruthy();
    expect(orderService.getOrderById).toHaveBeenCalledWith(55);
    expect(component.canCancel).toBe(true);
  });

  it('should cancel an eligible order', () => {
    component.cancelOrder();

    expect(orderService.cancelOrder).toHaveBeenCalledWith(55);
    expect(component.order?.orderStatus).toBe('Cancelled');
    expect(component.canCancel).toBe(false);
    expect(component.successMessage).toContain('cancelled');
  });

  it('should handle cancellation errors', () => {
    orderService.cancelOrder.mockReturnValue(
      throwError(() => ({ error: 'Order cannot be cancelled.' }))
    );

    component.cancelOrder();

    expect(component.errorMessage).toBe('Order cannot be cancelled.');
  });
});

