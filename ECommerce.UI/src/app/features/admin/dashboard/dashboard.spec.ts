import { TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';

import { Dashboard } from './dashboard';
import { DashboardService } from '../../../core/services/dashboard.service';

describe('Dashboard', () => {
  let component: Dashboard;
  let fixture: any;
  let dashboardService: any;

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

  beforeEach(async () => {
    dashboardService = {
      getSummary: vi.fn().mockReturnValue(of(mockSummary)),
      getOrderStatusSummary: vi.fn().mockReturnValue(of(mockStatuses))
    };

    await TestBed.configureTestingModule({
      imports: [Dashboard],
      providers: [
        {
          provide: DashboardService,
          useValue: dashboardService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Dashboard);
    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  it('should create the dashboard component', () => {
    expect(component).toBeTruthy();
  });

  it('should load dashboard summary on initialization', () => {
    expect(dashboardService.getSummary).toHaveBeenCalled();

    expect(component.summary()).toEqual(mockSummary);
    expect(component.isLoading()).toBe(false);
  });

  it('should load order status information on initialization', () => {
    expect(
      dashboardService.getOrderStatusSummary
    ).toHaveBeenCalled();

    expect(component.orderStatuses()).toEqual(mockStatuses);
  });

  it('should calculate the total number of orders across statuses', () => {
    expect(component.totalStatusOrders()).toBe(25);
  });

  it('should display dashboard summary information', () => {
    const pageText = fixture.nativeElement.textContent;

    expect(pageText).toContain('Admin Dashboard');
    expect(pageText).toContain('Total Sales');
    expect(pageText).toContain('Total Orders');
    expect(pageText).toContain('Total Products');
    expect(pageText).toContain('Total Customers');
    expect(pageText).toContain('Low Stock Products');
    expect(pageText).toContain('Out of Stock Products');
  });

  it('should refresh dashboard information when refresh is called', () => {
    dashboardService.getSummary.mockClear();
    dashboardService.getOrderStatusSummary.mockClear();

    component.refresh();

    expect(dashboardService.getSummary).toHaveBeenCalled();
    expect(
      dashboardService.getOrderStatusSummary
    ).toHaveBeenCalled();
  });

  it('should show an error message when summary loading fails', () => {
    dashboardService.getSummary.mockReturnValue(
      throwError(() => new Error('API error'))
    );

    component.loadDashboard();

    expect(component.errorMessage()).toContain(
      'Unable to load dashboard'
    );

    expect(component.isLoading()).toBe(false);
  });

  it('should use an empty status list when status loading fails', () => {
    dashboardService.getOrderStatusSummary.mockReturnValue(
      throwError(() => new Error('API error'))
    );

    component.loadDashboard();

    expect(component.orderStatuses()).toEqual([]);
  });
});
