
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface InventoryItem {
  inventoryId: number;
  productId: number;
  productName: string;
  availableStock: number;
  reorderLevel: number;
  lastUpdated: string;
  isLowStock: boolean;
  isOutOfStock: boolean;
}

export interface StockAdjustment {
  quantity: number;
  reason: string;
}

export interface ReorderLevelUpdate {
  reorderLevel: number;
}

@Injectable({
  providedIn: 'root'
})
export class InventoryService {
  private readonly apiUrl = 'http://localhost:5139/api/inventory';
  private http = inject(HttpClient);

  getAll(): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(this.apiUrl);
  }

  getLowStock(): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(`${this.apiUrl}/low-stock`);
  }

  getOutOfStock(): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(`${this.apiUrl}/out-of-stock`);
  }

  adjustStock(
    productId: number,
    data: StockAdjustment
  ): Observable<InventoryItem> {
    return this.http.post<InventoryItem>(
      `${this.apiUrl}/${productId}/adjust`,
      data
    );
  }

  updateReorderLevel(
    productId: number,
    data: ReorderLevelUpdate
  ): Observable<InventoryItem> {
    return this.http.put<InventoryItem>(
      `${this.apiUrl}/${productId}/reorder-level`,
      data
    );
  }
}
