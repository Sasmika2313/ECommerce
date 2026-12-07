
import { Routes } from '@angular/router';
import { Home } from './features/home/home';
import { CategoryManagement } from './features/categories/category-management/category-management';
import { ProductCatalogue } from './features/products/product-catalogue/product-catalogue';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'categories', component: CategoryManagement },
  { path: 'products', component: ProductCatalogue }
];
