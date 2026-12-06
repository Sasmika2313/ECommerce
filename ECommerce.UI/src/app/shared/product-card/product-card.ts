import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-product-card',
  standalone: true,
  template: `
    <h3>{{ productName }}</h3>
    <button (click)="selectProduct.emit(productName)">
      Select
    </button>
  `
})
export class ProductCard {
  @Input() productName = '';
  @Output() selectProduct = new EventEmitter<string>();
}
