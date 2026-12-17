import { Component } from '@angular/core';
import { MaskPipe } from './mask-pipe';
import { GradePipe } from './grade-pipe';
import { FileSizePipe } from './file-size-pipe';
import { DiscountPipe } from './discount-pipe';
import { Card } from './card/card';
import { SlicePipe,
  UpperCasePipe,
  LowerCasePipe,
  TitleCasePipe,
  CurrencyPipe,
  DatePipe,
  DecimalPipe,
  PercentPipe,
  JsonPipe,
} from '@angular/common';

@Component({
  selector: 'app-root',
  imports: [
    UpperCasePipe,
    LowerCasePipe,
    TitleCasePipe,
    CurrencyPipe,
    DatePipe,
    DecimalPipe,
    PercentPipe,
    JsonPipe,
    SlicePipe,
    MaskPipe,
    GradePipe,
    FileSizePipe,
    DiscountPipe,
    Card
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  
  
}