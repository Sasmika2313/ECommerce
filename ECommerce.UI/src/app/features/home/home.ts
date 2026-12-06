
import { Component, OnInit } from '@angular/core';
import { ProductCard } from '../../shared/product-card/product-card';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [ProductCard],
  template: `
    <h2>{{ title }}</h2>

    <input
      [value]="productName"
      (input)="updateName($event)"
    />

    <p>Product: {{ productName }}</p>

    <app-product-card
      [productName]="'Laptop'"
      (selectProduct)="onProductSelected($event)">
    </app-product-card>

    <button (click)="showMessage()">Click Me</button>
  `
})
export class Home implements OnInit {
  title = 'Welcome to E-Commerce!';
  productName = 'Laptop';

  ngOnInit() {
    console.log('Home component initialized');
  }

  updateName(event: Event) {
    this.productName = (event.target as HTMLInputElement).value;
  }

  onProductSelected(name: string) {
    alert(name + ' selected!');
  }

  showMessage() {
    alert('Welcome!');
  }
}
