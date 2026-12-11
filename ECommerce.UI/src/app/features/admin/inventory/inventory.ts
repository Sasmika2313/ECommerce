
import {
  Component,
  OnInit,
  signal,
  computed,
  inject
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';

import {
  InventoryService,
  InventoryItem
} from '../../../core/services/inventory.service';

type InventoryFilter = 'all' | 'low' | 'out';

@Component({
  selector: 'app-inventory',
  standalone: true,
  imports: [FormsModule, DatePipe],
  templateUrl: './inventory.html',
  styleUrl: './inventory.css'
})
export class Inventory implements OnInit {
  private inventoryService = inject(InventoryService);

  inventoryItems = signal<InventoryItem[]>([]);
  selectedFilter = signal<InventoryFilter>('all');

  isLoading = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  selectedProductId = signal<number | null>(null);

  adjustmentQuantity = 1;
  adjustmentReason = '';

  reorderLevelValue = 5;

  filteredItems = computed(() => {
    const items = this.inventoryItems();
    const filter = this.selectedFilter();

    if (filter === 'low') {
      return items.filter(item => item.isLowStock);
    }

    if (filter === 'out') {
      return items.filter(item => item.isOutOfStock);
    }

    return items;
  });

  lowStockCount = computed(() =>
    this.inventoryItems().filter(item => item.isLowStock).length
  );

  outOfStockCount = computed(() =>
    this.inventoryItems().filter(item => item.isOutOfStock).length
  );

  ngOnInit(): void {
    this.loadInventory();
  }

  loadInventory(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.inventoryService.getAll().subscribe({
      next: (data) => {
        this.inventoryItems.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set(
          'Unable to load inventory. Check the API and your Admin login.'
        );
        this.isLoading.set(false);
      }
    });
  }

  changeFilter(filter: InventoryFilter): void {
    this.selectedFilter.set(filter);
  }

  selectProduct(item: InventoryItem): void {
    this.selectedProductId.set(item.productId);
    this.adjustmentQuantity = 1;
    this.adjustmentReason = '';
    this.reorderLevelValue = item.reorderLevel;

    this.errorMessage.set('');
    this.successMessage.set('');
  }

  adjustStock(): void {
    const productId = this.selectedProductId();

    if (productId === null) {
      this.errorMessage.set('Select a product first.');
      return;
    }

    if (!Number.isInteger(this.adjustmentQuantity) ||
      this.adjustmentQuantity === 0) {
      this.errorMessage.set('Quantity must be a non-zero whole number.');
      return;
    }

    if (!this.adjustmentReason.trim()) {
      this.errorMessage.set('Please enter a reason for the adjustment.');
      return;
    }

    this.errorMessage.set('');
    this.successMessage.set('');

    this.inventoryService.adjustStock(productId, {
      quantity: this.adjustmentQuantity,
      reason: this.adjustmentReason.trim()
    }).subscribe({
      next: () => {
        this.successMessage.set('Stock updated successfully.');
        this.selectedProductId.set(null);
        this.loadInventory();
      },
      error: (error) => {
        this.errorMessage.set(
          error.error?.message || 'Unable to adjust stock.'
        );
      }
    });
  }

  updateReorderLevel(): void {
    const productId = this.selectedProductId();

    if (productId === null) {
      this.errorMessage.set('Select a product first.');
      return;
    }

    if (!Number.isInteger(this.reorderLevelValue) ||
      this.reorderLevelValue < 0) {
      this.errorMessage.set('Reorder level must be zero or greater.');
      return;
    }

    this.errorMessage.set('');
    this.successMessage.set('');

    this.inventoryService.updateReorderLevel(productId, {
      reorderLevel: this.reorderLevelValue
    }).subscribe({
      next: () => {
        this.successMessage.set('Reorder level updated successfully.');
        this.selectedProductId.set(null);
        this.loadInventory();
      },
      error: (error) => {
        this.errorMessage.set(
          error.error?.message || 'Unable to update reorder level.'
        );
      }
    });
  }

  cancelSelection(): void {
    this.selectedProductId.set(null);
    this.errorMessage.set('');
    this.successMessage.set('');
  }
}
