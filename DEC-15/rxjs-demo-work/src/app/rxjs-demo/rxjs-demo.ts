// import { Component } from '@angular/core';
// import { Observable } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs-demo.html',
//   styleUrl: './rxjs-demo.css'
// })
// export class RxjsDemo {

//   startObservable() {

//   let observable = new Observable<number>(subscriber => {

//     subscriber.next(10);
//     subscriber.next(20);
//     subscriber.next(30);
//     subscriber.error('Something went wrong');

//     subscriber.complete();

//   });

//   observable.subscribe({

//     next: value => {
//       console.log('Received:', value);
//     },

//     error: err => {
//       console.log('Error:', err);
//     },

//     complete: () => {
//       console.log('Execution completed');
//     }

//   });

// }

// //   }
// import { Component } from '@angular/core';
// import { Observable } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs-demo.html',
//   styleUrl: './rxjs-demo.css'
// })
// export class RxjsDemo {

//   startObservable() {

//   let observable = new Observable<number>(subscriber => {

//     subscriber.next(1500);
//     subscriber.next(1550);
//     subscriber.next(1480);

//     subscriber.error('Connection to server lost');

//   });

//   observable.subscribe({

//     next: price => {
//       console.log('Current stock price:', price);
//     },

//     error: err => {
//       console.log('Connection failed:', err);
//     },

//     complete: () => {
//       console.log('Market closed');
//     }

//   });

// }

// // }
// import { Component } from '@angular/core';
// import { Observable, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs-demo.html',
//   styleUrl: './rxjs-demo.css'
// })
// export class RxjsDemo {

//   subscription?: Subscription;

//   startObservable() {

//     this.stopObservable();

//     let observable = new Observable<number>(subscriber => {

//       let timer = setInterval(() => {

//         let temperature = Math.floor(Math.random() * 15) + 20;

//         subscriber.next(temperature);

//       }, 1000);

//       return () => {
//         clearInterval(timer); // SetInterval, ClearInterval, SetTimeout, ClearTimeout, SetImmediate, ClearImmediate, RequestAnimationFrame, CancelAnimationFrame
//         console.log('Sensor stopped');
//       };

//     });

//     this.subscription = observable.subscribe({

//       next: temperature => {
//         console.log('Temperature:', temperature);
//       },

//       error: err => {
//         console.log('Error:', err);
//       },

//       complete: () => {
//         console.log('Completed');
//       }

//     });

//   }

//   stopObservable() {

//     this.subscription?.unsubscribe();

//   }

// // }
// import { Component, signal, OnDestroy } from '@angular/core';
// import { FormsModule } from '@angular/forms';
// import { interval, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [FormsModule],
//   templateUrl: './rxjs-demo.html',
//   styleUrl: './rxjs-demo.css'
// })
// export class RxjsDemo implements OnDestroy {

//   counter = signal(0);

//   startTime: number | null = 0;

//   subscription?: Subscription;

//   getTime() {
//     if (this.startTime === null) return;

//     this.stopCounter();
//     this.counter.set(this.startTime);
//   }

//   startCounter() {

//     this.subscription?.unsubscribe();

//     this.subscription = interval(1000).subscribe(() => {
//       if(this.counter()==0){
//         this.stopCounter();
//         return;
//       }

//       this.counter.update(value => value - 1);

//       console.log('Counter:', this.counter());

//     });

//   }

//   stopCounter() {
//     this.subscription?.unsubscribe();
//   }

//   resetCounter() {
//     this.stopCounter();
//     this.counter.set(0);
//     this.startTime = 0;
//   }

//   ngOnDestroy() {
//     this.stopCounter();
//   }

// }


// import { Component } from '@angular/core';
// import { timer, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs-demo.html',
//   styleUrl: './rxjs-demo.css'
// })
// export class RxjsDemo {

//   subscription?: Subscription;

//   startObservable() {

//   console.log('Started');

//   timer(5000).subscribe({

//     next: value => console.log('Timer fired:', value),

//     complete: () => console.log('Completed')

//   });

// }

//   stopObservable() {
//     this.subscription?.unsubscribe();
//   }

// }

// import { Component, OnDestroy } from '@angular/core';
// import { timer, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-rxjs-demo',
//   imports: [],
//   templateUrl: './rxjs-demo.html',
//   styleUrl: './rxjs-demo.css'
// })
// export class RxjsDemo implements OnDestroy {

//   subscription?: Subscription;

//   startObservable() {

//     this.stopObservable();

//     console.log('Started');

//     this.subscription = timer(3000, 1000).subscribe({

//       next: value => console.log('Timer fired:', value), // incremented by 1 every second after the initial delay of 3 seconds

//       error: err => console.log('Error:', err),

//       complete: () => console.log('Completed')

//     });

//   }

//   stopObservable() {

//     this.subscription?.unsubscribe();

//   }

//   ngOnDestroy() {

//     this.stopObservable();

//   }

// // }
// import { Component } from '@angular/core';
// import { interval } from 'rxjs';
// import { map, filter, take } from 'rxjs/operators';

// @Component({
//   selector: 'app-rxjs-demo',
//   standalone: true,
//   imports: [],
//   templateUrl: './rxjs-demo.html',
//   styleUrl: './rxjs-demo.css'
// })
// export class RxjsDemo {

//   startObservable() {
//     interval(1000).pipe(
//       map(value => value * 10),
//       filter(value => value > 20),
//       take(5)
//     ).subscribe({
//       next: (value) => console.log('Value:', value),
//       error: (err) => console.error('Error:', err),
//       complete: () => console.log('Observable completed!')
//     });
//   }

// }

// import { Component } from '@angular/core';
// import { of, interval } from 'rxjs';
// import { map, filter, take } from 'rxjs/operators';

// @Component({
//   selector: 'app-rxjs-demo',
//   standalone: true,
//   imports: [],
//   templateUrl: './rxjs-demo.html',
//   styleUrl: './rxjs-demo.css'
// })
// export class RxjsDemo {

//   task1() {
//     of(1, 2, 3, 4, 5).pipe(
//       map(num => num * num)
//     ).subscribe(result => console.log('1. Square:', result));
//   }

//   task2() {
//     of(35000, 52000, 48000, 75000, 50000, 90000).pipe(
//       filter(salary => salary > 50000)
//     ).subscribe(salary => console.log('2. Salary > ₹50,000:', salary));
//   }

//   task3() {
//     interval(1000).pipe(
//       take(10)
//     ).subscribe({
//       next: num => console.log('3. Number:', num),
//       complete: () => console.log('3. Completed generating 10 numbers!')
//     });
//   }

//   task4() {
//     interval(1000).pipe(
//       map(val => (val + 1) * 5), 
//       take(10)
//     ).subscribe({
//       next: multiple => console.log('4. Multiple of 5:', multiple),
//       complete: () => console.log('4. Completed 10 multiples of 5!')
//     });
//   }

//   task5() {
//     interval(1000).pipe(
//       filter(num => num % 2 === 0),
//       map(evenNum => evenNum * evenNum),
//       take(5)
//     ).subscribe({
//       next: square => console.log('5. Even Square:', square),
//       complete: () => console.log('5. Completed 5 even squares!')
//     });
//   }

// }
import { Component } from '@angular/core';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-rxjs-demo',
  imports: [],
  templateUrl: './rxjs-demo.html',
  styleUrl: './rxjs-demo.css'
})
export class RxjsDemo {

  startObservable() {

    let subject = new Subject<number>();

    subject.subscribe(value => {
      console.log('Subscriber 1:', value);
    });

    subject.next(10);
    subject.next(20);
    subject.subscribe(value => {
      console.log('Subscriber 2:', value);
    });

    subject.next(30);

    subject.complete();

  }

}