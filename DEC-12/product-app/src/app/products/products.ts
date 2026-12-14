import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './products.html'
})
export class ProductsComponent {
  products = [
    { id: 101, name: 'Laptop', price: 55000, details: '16GB RAM, 512GB SSD, Intel Core i7' },
    { id: 102, name: 'Smartphone', price: 25000, details: '6.5-inch AMOLED, 128GB Storage, 5G' },
    { id: 103, name: 'Monitor', price: 12000, details: '24-inch Full HD IPS Display, 75Hz' },
    { id: 104, name: 'Keyboard', price: 1500, details: 'Mechanical Backlit USB Keyboard' },
    { id: 105, name: 'Mouse', price: 800, details: 'Wireless Optical Ergonomic Mouse' }
  ];
}