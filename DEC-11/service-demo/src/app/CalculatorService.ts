import { Service } from '@angular/core';

@Service()
export class CalculatorService {
    a=10;
    b=20;
    Add(a:number,b:number) {
        return a + b;
    }   
    Sub(a:number,b:number) {
        return a - b;
    }   
    Mul(a:number,b:number) {
        return a * b;
    }   
    Div(a:number,b:number) {
        return a / b;
    }   


}
