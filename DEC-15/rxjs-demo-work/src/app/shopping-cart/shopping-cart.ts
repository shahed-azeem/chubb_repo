import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BehaviorSubject, Subscription } from 'rxjs';

@Component({
  selector: 'app-shopping-cart',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './shopping-cart.html',
  styleUrls: ['./shopping-cart.css']
})
export class ShoppingCart {
  private cartSubject = new BehaviorSubject<number>(0);
  cartCount = 0;

  sub1: Subscription | null = null;
  sub2: Subscription | null = null;

  sub1Value: number | null = null;
  sub2Value: number | null = null;

  logs: string[] = [];

  constructor() {
    this.cartSubject.subscribe(count => {
      this.cartCount = count;
    });
  }

  addProduct() {
    this.cartSubject.next(this.cartSubject.value + 1);
  }

  removeProduct() {
    if (this.cartSubject.value > 0) {
      this.cartSubject.next(this.cartSubject.value - 1);
    }
  }

  toggleSub1() {
    if (this.sub1) {
      this.sub1.unsubscribe();
      this.sub1 = null;
      this.sub1Value = null;
      this.logs.push('Subscriber 1 unsubscribed');
    } else {
      this.sub1 = this.cartSubject.subscribe(val => {
        this.sub1Value = val;
        this.logs.push(`Subscriber 1 received: ${val}`);
      });
    }
  }

  toggleSub2() {
    if (this.sub2) {
      this.sub2.unsubscribe();
      this.sub2 = null;
      this.sub2Value = null;
      this.logs.push('Subscriber 2 unsubscribed');
    } else {
      this.sub2 = this.cartSubject.subscribe(val => {
        this.sub2Value = val;
        this.logs.push(`Subscriber 2 received: ${val}`);
      });
    }
  }

  resetDemo() {
    if (this.sub1) {
      this.sub1.unsubscribe();
      this.sub1 = null;
    }
    if (this.sub2) {
      this.sub2.unsubscribe();
      this.sub2 = null;
    }
    this.sub1Value = null;
    this.sub2Value = null;
    this.logs = [];
    this.cartSubject.next(0);
  }
}