import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Products } from './products/products';
import { AboutUs } from './about-us/about-us';
import { ContactUs } from './contact-us/contact-us';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: Home },
  { path: 'products', component: Products },
  { path: 'about-us', component: AboutUs },
  { path: 'contact-us', component: ContactUs }
];