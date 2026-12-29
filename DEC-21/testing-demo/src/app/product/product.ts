import { Component, inject, signal } from '@angular/core';
import { Discount } from '../discount';

@Component({
  imports: [],
  selector: 'app-product',
  styleUrl: './product.css',
  templateUrl: './product.html',
})
export class Product {
  private readonly discountService = inject(Discount);
  readonly productPrice = signal(2000);
  readonly finalPrice = signal<number | null>(null);

  calculateFinalPrice(): void {
    const discountPercentage = this.discountService.getDiscountPercentage();
    const discountedPrice =
      this.productPrice() * (1 - discountPercentage / 100);

    this.finalPrice.set(discountedPrice);
  }
}
