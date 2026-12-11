import { TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';

import { Inventory } from './inventory';
import { InventoryService } from '../../../core/services/inventory.service';

describe('Inventory', () => {
  let component: Inventory;
  let fixture: any;
  let inventoryService: any;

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

  beforeEach(async () => {
    inventoryService = {
      getAll: vi.fn().mockReturnValue(of(mockInventory)),
      adjustStock: vi.fn().mockReturnValue(of(mockInventory[0])),
      updateReorderLevel: vi.fn().mockReturnValue(of(mockInventory[0]))
    };

    await TestBed.configureTestingModule({
      imports: [Inventory],
      providers: [
        {
          provide: InventoryService,
          useValue: inventoryService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Inventory);
    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  it('should create the inventory component', () => {
    expect(component).toBeTruthy();
  });

  it('should load inventory records on initialization', () => {
    expect(inventoryService.getAll).toHaveBeenCalled();

    expect(component.inventoryItems()).toEqual(mockInventory);
    expect(component.isLoading()).toBe(false);
  });

  it('should calculate the total number of low-stock products', () => {
    expect(component.lowStockCount()).toBe(1);
  });

  it('should calculate the total number of out-of-stock products', () => {
    expect(component.outOfStockCount()).toBe(1);
  });

  it('should show all products when the all filter is selected', () => {
    component.changeFilter('all');

    expect(component.filteredItems().length).toBe(3);
  });

  it('should show only low-stock products when the low filter is selected', () => {
    component.changeFilter('low');

    expect(component.filteredItems().length).toBe(1);
    expect(component.filteredItems()[0].productName)
      .toBe('Keyboard');
  });

  it('should show only out-of-stock products when the out filter is selected', () => {
    component.changeFilter('out');

    expect(component.filteredItems().length).toBe(1);
    expect(component.filteredItems()[0].productName)
      .toBe('Mouse');
  });

  it('should select a product for inventory management', () => {
    component.selectProduct(mockInventory[0]);

    expect(component.selectedProductId()).toBe(10);
    expect(component.reorderLevelValue).toBe(5);
    expect(component.adjustmentQuantity).toBe(1);
    expect(component.adjustmentReason).toBe('');
  });

  it('should not adjust stock when no product is selected', () => {
    component.adjustStock();

    expect(inventoryService.adjustStock).not.toHaveBeenCalled();
    expect(component.errorMessage()).toBe('Select a product first.');
  });

  it('should reject a zero stock adjustment', () => {
    component.selectProduct(mockInventory[0]);
    component.adjustmentQuantity = 0;
    component.adjustmentReason = 'Stock correction';

    component.adjustStock();

    expect(inventoryService.adjustStock).not.toHaveBeenCalled();
    expect(component.errorMessage()).toContain(
      'non-zero whole number'
    );
  });

  it('should reject a decimal stock adjustment', () => {
    component.selectProduct(mockInventory[0]);
    component.adjustmentQuantity = 2.5;
    component.adjustmentReason = 'Stock correction';

    component.adjustStock();

    expect(inventoryService.adjustStock).not.toHaveBeenCalled();
    expect(component.errorMessage()).toContain(
      'non-zero whole number'
    );
  });

  it('should require a reason for stock adjustment', () => {
    component.selectProduct(mockInventory[0]);
    component.adjustmentQuantity = 5;
    component.adjustmentReason = '   ';

    component.adjustStock();

    expect(inventoryService.adjustStock).not.toHaveBeenCalled();
    expect(component.errorMessage()).toContain(
      'reason'
    );
  });

  it('should adjust stock with the selected product and reason', () => {
    component.selectProduct(mockInventory[0]);
    component.adjustmentQuantity = 5;
    component.adjustmentReason = '  New stock received  ';

    component.adjustStock();

    expect(inventoryService.adjustStock).toHaveBeenCalledWith(
      10,
      {
        quantity: 5,
        reason: 'New stock received'
      }
    );

    expect(component.successMessage()).toBe(
      'Stock updated successfully.'
    );

    expect(component.selectedProductId()).toBe(null);
  });

  it('should reject a negative reorder level', () => {
    component.selectProduct(mockInventory[0]);
    component.reorderLevelValue = -1;

    component.updateReorderLevel();

    expect(
      inventoryService.updateReorderLevel
    ).not.toHaveBeenCalled();

    expect(component.errorMessage()).toContain(
      'zero or greater'
    );
  });

  it('should update the reorder level', () => {
    component.selectProduct(mockInventory[0]);
    component.reorderLevelValue = 8;

    component.updateReorderLevel();

    expect(
      inventoryService.updateReorderLevel
    ).toHaveBeenCalledWith(
      10,
      { reorderLevel: 8 }
    );

    expect(component.successMessage()).toBe(
      'Reorder level updated successfully.'
    );

    expect(component.selectedProductId()).toBe(null);
  });

  it('should clear the selected product when cancelSelection is called', () => {
    component.selectProduct(mockInventory[0]);

    component.cancelSelection();

    expect(component.selectedProductId()).toBe(null);
    expect(component.errorMessage()).toBe('');
    expect(component.successMessage()).toBe('');
  });

  it('should display an error when inventory loading fails', () => {
    inventoryService.getAll.mockReturnValue(
      throwError(() => new Error('API error'))
    );

    component.loadInventory();

    expect(component.errorMessage()).toContain(
      'Unable to load inventory'
    );

    expect(component.isLoading()).toBe(false);
  });

  it('should display an error when stock adjustment fails', () => {
    inventoryService.adjustStock.mockReturnValue(
      throwError(() => ({
        error: { message: 'Insufficient stock' }
      }))
    );

    component.selectProduct(mockInventory[0]);
    component.adjustmentQuantity = -100;
    component.adjustmentReason = 'Correction';

    component.adjustStock();

    expect(component.errorMessage()).toBe('Insufficient stock');
  });

  it('should display an error when reorder level update fails', () => {
    inventoryService.updateReorderLevel.mockReturnValue(
      throwError(() => ({
        error: { message: 'Update failed' }
      }))
    );

    component.selectProduct(mockInventory[0]);
    component.reorderLevelValue = 10;

    component.updateReorderLevel();

    expect(component.errorMessage()).toBe('Update failed');
  });
});
