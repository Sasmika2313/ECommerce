import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { Order, OrderService } from '../../../core/services/order.service';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './order-details.html',
  styleUrl: './order-details.css'
})
export class OrderDetails implements OnInit {
  order: Order | null = null;
  isLoading = false;
  isCancelling = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private route: ActivatedRoute,
    private orderService: OrderService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    const orderId = Number(this.route.snapshot.paramMap.get('id'));
    if (!orderId || orderId <= 0) {
      this.errorMessage = 'Invalid order ID.';
      return;
    }

    this.loadOrder(orderId);
  }

  get canCancel(): boolean {
    return (
      this.order !== null &&
      (this.order.orderStatus === 'Pending' ||
        this.order.orderStatus === 'Confirmed')
    );
  }

  loadOrder(orderId: number): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.orderService.getOrderById(orderId).subscribe({
      next: order => {
        this.order = order;
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: err => {
        this.errorMessage =
          err.status === 403
            ? 'You are not authorized to view this order.'
            : 'Unable to load order details.';
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  cancelOrder(): void {
    if (!this.order || !this.canCancel) {
      return;
    }

    this.isCancelling = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.orderService.cancelOrder(this.order.orderId).subscribe({
      next: updatedOrder => {
        this.order = updatedOrder;
        this.isCancelling = false;
        this.successMessage = 'Order cancelled successfully.';
        this.cdr.markForCheck();
      },
      error: err => {
        this.isCancelling = false;
        this.errorMessage =
          typeof err.error === 'string'
            ? err.error
            : err.error?.message || 'Unable to cancel this order.';
        this.cdr.markForCheck();
      }
    });
  }
}

