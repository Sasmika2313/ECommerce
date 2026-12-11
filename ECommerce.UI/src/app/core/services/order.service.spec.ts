import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';

import { Order, OrderService } from './order.service';

describe('OrderService', () => {
  let service: OrderService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5139/api/order';

  const mockOrder: Order = {
    orderId: 101,
    userId: 1,
    orderDate: '2026-12-10T10:00:00Z',
    totalAmount: 50000,
    orderStatus: 'Confirmed',
    deliveryAddress: '123 Main Street, Bengaluru, 560001',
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
      orderId: 101,
      paymentMethod: 'Card',
      amount: 50000,
      paymentStatus: 'Completed'
    }
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        OrderService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(OrderService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should place an order via checkout', () => {
    const requestPayload = {
      deliveryAddress: '123 Main Street, Bengaluru, 560001',
      paymentMethod: 'Card'
    };

    service.checkout(requestPayload).subscribe(order => {
      expect(order).toEqual(mockOrder);
    });

    const req = httpMock.expectOne(`${apiUrl}/checkout`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(requestPayload);
    req.flush(mockOrder);
  });

  it('should handle checkout errors from the backend', () => {
    let capturedStatus = 0;
    let capturedError = '';

    service.checkout({
      deliveryAddress: '123 Main Street, Bengaluru, 560001',
      paymentMethod: 'Card'
    }).subscribe({
      next: () => {
        throw new Error('Expected checkout to fail');
      },
      error: err => {
        capturedStatus = err.status;
        capturedError = err.error;
      }
    });

    const req = httpMock.expectOne(`${apiUrl}/checkout`);
    req.flush('Insufficient stock.', { status: 400, statusText: 'Bad Request' });

    expect(capturedStatus).toBe(400);
    expect(capturedError).toBe('Insufficient stock.');
  });

  it('should fetch customer orders', () => {
    service.getMyOrders().subscribe(orders => {
      expect(orders).toEqual([mockOrder]);
    });

    const req = httpMock.expectOne(apiUrl);
    expect(req.request.method).toBe('GET');
    req.flush([mockOrder]);
  });

  it('should fetch order details by id', () => {
    service.getOrderById(101).subscribe(order => {
      expect(order).toEqual(mockOrder);
    });

    const req = httpMock.expectOne(`${apiUrl}/101`);
    expect(req.request.method).toBe('GET');
    req.flush(mockOrder);
  });

  it('should cancel an order', () => {
    const cancelledOrder: Order = { ...mockOrder, orderStatus: 'Cancelled' };

    service.cancelOrder(101).subscribe(order => {
      expect(order.orderStatus).toBe('Cancelled');
    });

    const req = httpMock.expectOne(`${apiUrl}/101/cancel`);
    expect(req.request.method).toBe('POST');
    req.flush(cancelledOrder);
  });
});

