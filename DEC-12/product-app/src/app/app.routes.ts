import { Routes } from '@angular/router';
import { ProductsComponent } from './products/products';
import { ProductDetailsComponent } from './product-details/product-details';

export const routes: Routes = [
  { path: '', redirectTo: 'products', pathMatch: 'full' },
  { path: 'products', component: ProductsComponent },
  { path: 'product-details/:id/:name', component: ProductDetailsComponent }
];