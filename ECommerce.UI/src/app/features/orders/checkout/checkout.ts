import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import {
  AbstractControl,
  FormArray,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { Cart, CartService } from '../../../core/services/cart.service';
import { OrderService } from '../../../core/services/order.service';

export function noWhitespaceValidator(
  control: AbstractControl
): ValidationErrors | null {
  const value = control.value;
  if (typeof value === 'string' && value.length > 0 && value.trim().length === 0) {
    return { whitespace: true };
  }
  return null;
}

export function postalCodeValidator(
  control: AbstractControl
): ValidationErrors | null {
  const value = typeof control.value === 'string' ? control.value.trim() : '';
  if (!value) {
    return null;
  }
  return /^\d{5,6}$/.test(value) ? null : { invalidPostalCode: true };
}

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [ReactiveFormsModule, CurrencyPipe, RouterLink],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class Checkout implements OnInit {
  cart: Cart | null = null;
  isLoading = false;
  isSubmitting = false;
  errorMessage = '';

  readonly paymentMethods = [
    { value: 'Card', label: 'Credit / Debit Card' },
    { value: 'UPI', label: 'UPI' },
    { value: 'NetBanking', label: 'Net Banking' },
    { value: 'CashOnDelivery', label: 'Cash on Delivery' }
  ];

  checkoutForm = new FormGroup({
    deliveryAddress: new FormGroup({
      street: new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.minLength(5),
          Validators.maxLength(200),
          noWhitespaceValidator
        ]
      }),
      city: new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.minLength(2),
          Validators.maxLength(100),
          noWhitespaceValidator
        ]
      }),
      state: new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.minLength(2),
          Validators.maxLength(100),
          noWhitespaceValidator
        ]
      }),
      postalCode: new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          postalCodeValidator
        ]
      })
    }),
    paymentMethod: new FormControl('Card', {
      nonNullable: true,
      validators: [Validators.required]
    }),
    items: new FormArray<FormGroup>([])
  });

  constructor(
    private cartService: CartService,
    private orderService: OrderService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadCart();
  }

  get deliveryAddressGroup(): FormGroup {
    return this.checkoutForm.get('deliveryAddress') as FormGroup;
  }

  get itemsArray(): FormArray<FormGroup> {
    return this.checkoutForm.get('items') as FormArray<FormGroup>;
  }

  get totalAmount(): number {
    return this.itemsArray.controls.reduce((sum, group) => {
      const price = Number(group.get('unitPrice')?.value ?? 0);
      const qty = Number(group.get('quantity')?.value ?? 0);
      return sum + price * qty;
    }, 0);
  }

  loadCart(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.cartService.getCart().subscribe({
      next: cart => {
        this.cart = cart;
        this.populateItemsFormArray(cart);
        this.isLoading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Unable to load your cart for checkout.';
        this.isLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  private populateItemsFormArray(cart: Cart): void {
    this.itemsArray.clear();
    for (const item of cart.items) {
      this.itemsArray.push(
        new FormGroup({
          productId: new FormControl(item.productId, { nonNullable: true }),
          productName: new FormControl(item.productName, { nonNullable: true }),
          unitPrice: new FormControl(item.unitPrice, { nonNullable: true }),
          quantity: new FormControl(item.quantity, {
            nonNullable: true,
            validators: [Validators.required, Validators.min(1)]
          })
        })
      );
    }
  }

  hasError(controlName: string, errorCode?: string): boolean {
    const control = this.deliveryAddressGroup.get(controlName);
    if (!control || !(control.touched || control.dirty)) {
      return false;
    }
    return errorCode ? control.hasError(errorCode) : control.invalid;
  }

  submitOrder(): void {
    this.errorMessage = '';

    if (this.itemsArray.length === 0) {
      this.errorMessage = 'Your cart is empty.';
      return;
    }

    if (this.checkoutForm.invalid) {
      this.checkoutForm.markAllAsTouched();
      return;
    }

    const address = this.deliveryAddressGroup.getRawValue();
    const formattedAddress =
      `${address.street.trim()}, ${address.city.trim()}, ${address.state.trim()} - ${address.postalCode.trim()}`;

    this.isSubmitting = true;

    this.orderService.checkout({
      deliveryAddress: formattedAddress,
      paymentMethod: this.checkoutForm.controls.paymentMethod.value
    }).subscribe({
      next: order => {
        this.isSubmitting = false;
        this.router.navigate(['/order-confirmation', order.orderId]);
      },
      error: err => {
        this.isSubmitting = false;
        this.errorMessage =
          typeof err.error === 'string'
            ? err.error
            : err.error?.message || 'Unable to place your order. Please try again.';
        this.cdr.markForCheck();
      }
    });
  }
}

