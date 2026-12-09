
import { Routes } from '@angular/router';

import { Home } from './features/home/home';
import { CategoryManagement } from './features/categories/category-management/category-management';
import { ProductCatalogue } from './features/products/product-catalogue/product-catalogue';
import { ProductDetails } from './features/products/product-details/product-details';
import { ShoppingCart } from './features/cart/shopping-cart/shopping-cart';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';

import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', component: Home },

  { path: 'login', component: Login },
  { path: 'register', component: Register },

  {
    path: 'categories',
    component: CategoryManagement,
    canActivate: [authGuard]
  },

  {
    path: 'products',
    component: ProductCatalogue,
    canActivate: [authGuard]
  },

  {
    path: 'products/:id',
    component: ProductDetails,
    canActivate: [authGuard]
  },

  {
    path: 'cart',
    component: ShoppingCart,
    canActivate: [authGuard]
  },

  { path: '**', redirectTo: '' }
];
