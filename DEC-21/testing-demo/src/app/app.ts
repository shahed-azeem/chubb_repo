import { Component, signal } from '@angular/core';
import { Product } from './product/product';
import { Temperature } from './temperature/temperature';

@Component({
  imports: [Product, Temperature],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('testing-demo');
}
