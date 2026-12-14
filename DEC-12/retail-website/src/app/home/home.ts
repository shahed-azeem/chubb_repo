import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {
  categories = ['Electronics', 'Fashion', 'Home & Kitchen', 'Books'];
  
  featuredDeals = [
    { name: 'Smartphone', discount: '20% OFF', price: 25000 },
    { name: 'Wireless Headphones', discount: '35% OFF', price: 3000 },
    { name: 'Smart Watch', discount: '15% OFF', price: 4500 }
  ];
}