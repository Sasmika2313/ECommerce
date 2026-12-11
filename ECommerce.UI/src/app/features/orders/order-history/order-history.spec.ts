import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';

import { OrderHistory } from './order-history';
import { Order, OrderService } from '../../../core/services/order.service';

describe('OrderHistory', () => {
  let component: OrderHistory;
  let fixture: any;
  let orderService: any;

  const mockOrders: Order[] = [
    {
      orderId: 55,
      userId: 1,
      orderDate: '2026-12-10T10:00:00Z',
      totalAmount: 50000,
      orderStatus: 'Confirmed',
      deliveryAddress: '123 Main Street, Bengaluru',
      items: [],
      payment: {
        paymentId: 1,
        orderId: 55,
        paymentMethod: 'Card',
        amount: 50000,
        paymentStatus: 'Completed'
      }
    }
  ];

  beforeEach(async () => {
    orderService = {
      getMyOrders: vi.fn().mockReturnValue(of(mockOrders))
    };

    await TestBed.configureTestingModule({
      imports: [OrderHistory],
      providers: [
        provideRouter([]),
        { provide: OrderService, useValue: orderService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(OrderHistory);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should load customer order history on init', () => {
    expect(component).toBeTruthy();
    expect(orderService.getMyOrders).toHaveBeenCalled();
    expect(component.orders.length).toBe(1);
    expect(component.orders[0].orderId).toBe(55);
  });
});

