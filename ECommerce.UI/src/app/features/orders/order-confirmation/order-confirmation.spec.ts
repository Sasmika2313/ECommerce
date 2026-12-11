import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';

import { OrderConfirmation } from './order-confirmation';
import { Order, OrderService } from '../../../core/services/order.service';

describe('OrderConfirmation', () => {
  let component: OrderConfirmation;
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
      getOrderById: vi.fn().mockReturnValue(of(mockOrder))
    };

    await TestBed.configureTestingModule({
      imports: [OrderConfirmation],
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

    fixture = TestBed.createComponent(OrderConfirmation);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should load the confirmed order by id', () => {
    expect(component).toBeTruthy();
    expect(orderService.getOrderById).toHaveBeenCalledWith(55);
    expect(component.order).toEqual(mockOrder);
  });
});

