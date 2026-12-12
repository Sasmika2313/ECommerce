
import { Routes } from '@angular/router';

import { Home } from './features/home/home';
import { CategoryManagement } from './features/categories/category-management/category-management';
import { ProductCatalogue } from './features/products/product-catalogue/product-catalogue';
import { ProductDetails } from './features/products/product-details/product-details';

import { ShoppingCart } from './features/cart/shopping-cart/shopping-cart';

import { Checkout } from './features/orders/checkout/checkout';
import { OrderConfirmation } from './features/orders/order-confirmation/order-confirmation';
import { OrderHistory } from './features/orders/order-history/order-history';
import { OrderDetails } from './features/orders/order-details/order-details';

import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';

import { Dashboard } from './features/admin/dashboard/dashboard';
import { Inventory } from './features/admin/inventory/inventory';

import {
  authGuard,
  adminGuard,
  customerGuard
} from './core/guards/auth.guard';

export const routes: Routes = [

  // Public pages
  {
    path: '',
    component: Home
  },

  {
    path: 'login',
    component: Login
  },

  {
    path: 'register',
    component: Register
  },

  // Authenticated pages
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

  // Customer-only pages
  {
    path: 'cart',
    component: ShoppingCart,
    canActivate: [customerGuard]
  },

  {
    path: 'checkout',
    component: Checkout,
    canActivate: [customerGuard]
  },

  {
    path: 'order-confirmation/:id',
    component: OrderConfirmation,
    canActivate: [customerGuard]
  },

  {
    path: 'orders',
    component: OrderHistory,
    canActivate: [customerGuard]
  },

  {
    path: 'orders/:id',
    component: OrderDetails,
    canActivate: [customerGuard]
  },

  // Admin-only pages
  {
    path: 'admin/dashboard',
    component: Dashboard,
    canActivate: [adminGuard]
  },

  {
    path: 'admin/inventory',
    component: Inventory,
    canActivate: [adminGuard]
  },

  // Unknown routes
  {
    path: '**',
    redirectTo: ''
  }
];
