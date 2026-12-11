import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';

import { InventoryService } from './inventory.service';

describe('InventoryService', () => {
  let service: InventoryService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5139/api/inventory';

  const mockInventory = [
    {
      inventoryId: 1,
      productId: 10,
      productName: 'Laptop',
      availableStock: 15,
      reorderLevel: 5,
      lastUpdated: '2026-12-11T10:00:00',
      isLowStock: false,
      isOutOfStock: false
    },
    {
      inventoryId: 2,
      productId: 20,
      productName: 'Keyboard',
      availableStock: 3,
      reorderLevel: 5,
      lastUpdated: '2026-12-11T10:00:00',
      isLowStock: true,
      isOutOfStock: false
    },
    {
      inventoryId: 3,
      productId: 30,
      productName: 'Mouse',
      availableStock: 0,
      reorderLevel: 5,
      lastUpdated: '2026-12-11T10:00:00',
      isLowStock: false,
      isOutOfStock: true
    }
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        InventoryService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(InventoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch all inventory records', () => {
    service.getAll().subscribe(response => {
      expect(response).toEqual(mockInventory);
      expect(response.length).toBe(3);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush(mockInventory);
  });

  it('should fetch low-stock products', () => {
    service.getLowStock().subscribe(response => {
      expect(response.length).toBe(1);
      expect(response[0].productName).toBe('Keyboard');
      expect(response[0].isLowStock).toBe(true);
    });

    const request = httpMock.expectOne(
      `${apiUrl}/low-stock`
    );

    expect(request.request.method).toBe('GET');

    request.flush([mockInventory[1]]);
  });

  it('should fetch out-of-stock products', () => {
    service.getOutOfStock().subscribe(response => {
      expect(response.length).toBe(1);
      expect(response[0].productName).toBe('Mouse');
      expect(response[0].isOutOfStock).toBe(true);
    });

    const request = httpMock.expectOne(
      `${apiUrl}/out-of-stock`
    );

    expect(request.request.method).toBe('GET');

    request.flush([mockInventory[2]]);
  });

  it('should adjust product stock', () => {
    const adjustment = {
      quantity: 10,
      reason: 'New stock received'
    };

    const updatedInventory = {
      ...mockInventory[0],
      availableStock: 25
    };

    service.adjustStock(10, adjustment).subscribe(response => {
      expect(response.availableStock).toBe(25);
    });

    const request = httpMock.expectOne(
      `${apiUrl}/10/adjust`
    );

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(adjustment);

    request.flush(updatedInventory);
  });

  it('should update the reorder level', () => {
    const reorderUpdate = {
      reorderLevel: 8
    };

    const updatedInventory = {
      ...mockInventory[0],
      reorderLevel: 8
    };

    service.updateReorderLevel(10, reorderUpdate)
      .subscribe(response => {
        expect(response.reorderLevel).toBe(8);
      });

    const request = httpMock.expectOne(
      `${apiUrl}/10/reorder-level`
    );

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(reorderUpdate);

    request.flush(updatedInventory);
  });
});
