import { Component,signal } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-temperature',
  styleUrl: './temperature.css',
  templateUrl: './temperature.html',
})
export class Temperature {
   temp=signal(24);

   increase(){
    if(this.temp()<30){
      this.temp.update(value => value + 1);
      return this.temp()
    }
    
    return 'Remains 30'
   }

   decrease(){
    if(this.temp()>16){
      this.temp.update(value=>value-1);
      return this.temp()
    }
    return 'Remains 16'
   }

   reset(){
     this.temp.set(24)
     return this.temp()
   }

   setTemp(value:number){
    this.temp.set(value);
   }
}
