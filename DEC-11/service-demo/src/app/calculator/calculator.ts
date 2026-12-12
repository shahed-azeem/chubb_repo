import { Component, inject, signal } from '@angular/core';
import { CalculatorService } from '../CalculatorService';

@Component({
  selector: 'app-calculator',
  templateUrl: './calculator.html',
  styleUrl: './calculator.css',
})
export class Calculator {
  calcService = inject(CalculatorService);
  result = signal<number | string>('Click an operation');

  onAdd() {
    this.result.set(this.calcService.Add(10,20));
  }

  onSub() {
    this.result.set(this.calcService.Sub(10,20));
  }

  onMul() {
    this.result.set(this.calcService.Mul(10,20));
  }

  onDiv() {
    this.result.set(this.calcService.Div(10,20));
  }
}