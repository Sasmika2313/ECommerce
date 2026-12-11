
import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { DecimalPipe } from '@angular/common';

import {
  DashboardService,
  DashboardSummary,
  OrderStatusSummary
} from '../../../core/services/dashboard.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [DecimalPipe],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {
  private dashboardService = inject(DashboardService);

  summary = signal<DashboardSummary | null>(null);
  orderStatuses = signal<OrderStatusSummary[]>([]);

  isLoading = signal(true);
  errorMessage = signal('');

  totalStatusOrders = computed(() =>
    this.orderStatuses().reduce((total, item) => total + item.count, 0)
  );

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.dashboardService.getSummary().subscribe({
      next: (data) => {
        this.summary.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set(
          'Unable to load dashboard. Check whether the API is running and you are logged in as Admin.'
        );
        this.isLoading.set(false);
      }
    });

    this.dashboardService.getOrderStatusSummary().subscribe({
      next: (data) => {
        this.orderStatuses.set(data);
      },
      error: () => {
        this.orderStatuses.set([]);
      }
    });
  }

  refresh(): void {
    this.loadDashboard();
  }
}
