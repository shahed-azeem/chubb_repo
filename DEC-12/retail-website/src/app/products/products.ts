import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products implements OnInit {
  allProducts = [
    { id: 1, name: 'Laptop', category: 'Electronics', price: 55000, rating: '4.5 ★' },
    { id: 2, name: 'Smartphone', category: 'Electronics', price: 25000, rating: '4.3 ★' },
    { id: 3, name: 'Running Shoes', category: 'Fashion', price: 2500, rating: '4.1 ★' },
    { id: 4, name: 'Coffee Maker', category: 'Home & Kitchen', price: 4000, rating: '4.6 ★' },
    { id: 5, name: 'Mechanical Keyboard', category: 'Electronics', price: 3500, rating: '4.8 ★' }
  ];

  filteredProducts = [...this.allProducts];
  searchTerm = '';

  constructor(private route: ActivatedRoute) {}

  ngOnInit() {
    this.route.queryParams.subscribe(params => {
      this.searchTerm = params['q'] || '';
      this.filteredProducts = this.allProducts.filter(p =>
        p.name.toLowerCase().includes(this.searchTerm.toLowerCase())
      );
    });
  }
}