import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';

import { DashboardService } from './dashboard.service';

describe('DashboardService', () => {
  let service: DashboardService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5139/api/dashboard';

  const mockSummary = {
    totalSales: 150000,
    totalOrders: 25,
    totalProducts: 40,
    totalCustomers: 18,
    lowStockProducts: 4,
    outOfStockProducts: 2
  };

  const mockStatuses = [
    { orderStatus: 'Pending', count: 5 },
    { orderStatus: 'Confirmed', count: 10 },
    { orderStatus: 'Delivered', count: 10 }
  ];

  const mockSales = [
    {
      date: '2026-12-10',
      totalSales: 50000,
      orderCount: 8
    },
    {
      date: '2026-12-11',
      totalSales: 75000,
      orderCount: 12
    }
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        DashboardService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(DashboardService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch dashboard summary', () => {
    service.getSummary().subscribe(response => {
      expect(response).toEqual(mockSummary);
      expect(response.totalSales).toBe(150000);
      expect(response.totalOrders).toBe(25);
    });

    const request = httpMock.expectOne(`${apiUrl}/summary`);

    expect(request.request.method).toBe('GET');

    request.flush(mockSummary);
  });

  it('should fetch order status summary', () => {
    service.getOrderStatusSummary().subscribe(response => {
      expect(response).toEqual(mockStatuses);
      expect(response.length).toBe(3);
    });

    const request = httpMock.expectOne(
      `${apiUrl}/order-statuses`
    );

    expect(request.request.method).toBe('GET');

    request.flush(mockStatuses);
  });

  it('should fetch sales statistics with date filters', () => {
    service.getSalesStatistics(
      '2026-12-01',
      '2026-12-11'
    ).subscribe(response => {
      expect(response).toEqual(mockSales);
      expect(response.length).toBe(2);
    });

    const request = httpMock.expectOne(req =>
      req.url === `${apiUrl}/sales`
    );

    expect(request.request.method).toBe('GET');
    expect(request.request.params.get('fromDate'))
      .toBe('2026-12-01');
    expect(request.request.params.get('toDate'))
      .toBe('2026-12-11');

    request.flush(mockSales);
  });
});
