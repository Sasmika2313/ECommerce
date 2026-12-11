
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface DashboardSummary {
  totalSales: number;
  totalOrders: number;
  totalProducts: number;
  totalCustomers: number;
  lowStockProducts: number;
  outOfStockProducts: number;
}

export interface OrderStatusSummary {
  orderStatus: string;
  count: number;
}

export interface SalesStatistic {
  date: string;
  totalSales: number;
  orderCount: number;
}

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private readonly apiUrl = 'http://localhost:5139/api/dashboard';
  private http = inject(HttpClient);

  getSummary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(`${this.apiUrl}/summary`);
  }

  getOrderStatusSummary(): Observable<OrderStatusSummary[]> {
    return this.http.get<OrderStatusSummary[]>(
      `${this.apiUrl}/order-statuses`
    );
  }

  getSalesStatistics(
    fromDate: string,
    toDate: string
  ): Observable<SalesStatistic[]> {
    const params = new HttpParams()
      .set('fromDate', fromDate)
      .set('toDate', toDate);

    return this.http.get<SalesStatistic[]>(
      `${this.apiUrl}/sales`,
      { params }
    );
  }
}
