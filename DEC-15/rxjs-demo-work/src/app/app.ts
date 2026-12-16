import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { RxjsDemo } from './rxjs-demo/rxjs-demo';
import { OfComponent } from './of-component/of-component';
import { submit } from '@angular/forms/signals';
import { PubSub } from './pub-sub/pub-sub';
import { ShoppingCart } from './shopping-cart/shopping-cart';
import { CricketScore } from './cricket-score/cricket-score';

@Component({
  imports: [RouterOutlet,CricketScore],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('rxjs-demo-work');
}
