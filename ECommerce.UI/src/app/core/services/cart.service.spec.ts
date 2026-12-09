
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';

import { CartService } from './cart.service';

describe('CartService', () => {
  let service: CartService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5139/api/cart';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        CartService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CartService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get the cart', () => {
    const response = { cartId: 1, items: [], total: 0 };

    service.getCart().subscribe(cart => {
      expect(cart).toEqual(response);
    });

    const request = httpMock.expectOne(apiUrl);
    expect(request.request.method).toBe('GET');
    request.flush(response);
  });

  it('should add an item', () => {
    const response = { cartId: 1, items: [], total: 0 };

    service.addItem(5, 2).subscribe(cart => {
      expect(cart).toEqual(response);
    });

    const request = httpMock.expectOne(`${apiUrl}/items`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      productId: 5,
      quantity: 2
    });
    request.flush(response);
  });

  it('should update an item quantity', () => {
    const response = { cartId: 1, items: [], total: 0 };

    service.updateItem(3, 4).subscribe(cart => {
      expect(cart).toEqual(response);
    });

    const request = httpMock.expectOne(`${apiUrl}/items/3`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ quantity: 4 });
    request.flush(response);
  });

  it('should remove an item', () => {
    const response = { cartId: 1, items: [], total: 0 };

    service.removeItem(3).subscribe(cart => {
      expect(cart).toEqual(response);
    });

    const request = httpMock.expectOne(`${apiUrl}/items/3`);
    expect(request.request.method).toBe('DELETE');
    request.flush(response);
  });
});
