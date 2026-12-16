// import { Component, OnDestroy } from '@angular/core';
// import { Subject, Subscription } from 'rxjs';

// @Component({
//   selector: 'app-pub-sub',
//   imports: [],
//   templateUrl: './pub-sub.html',
//   styleUrl: './pub-sub.css'
// })
// export class PubSub implements OnDestroy {

//   notifications = new Subject<string>();

//   user1?: Subscription;
//   user2?: Subscription;

//   subscribeUser1() {

//     this.user1?.unsubscribe();

//     this.user1 = this.notifications.subscribe(message => {
//       console.log('User 1:', message);
//     });

//   }

//   subscribeUser2() {

//     this.user2?.unsubscribe();

//     this.user2 = this.notifications.subscribe(message => {
//       console.log('User 2:', message);
//     });

//   }

//   sendNotification() {

//     this.notifications.next('New order received');

//   }

//   unsubscribeUser1() {

//     this.user1?.unsubscribe();

//   }

//   unsubscribeUser2() {

//     this.user2?.unsubscribe();

//   }

//   ngOnDestroy() {

//     this.user1?.unsubscribe();
//     this.user2?.unsubscribe();
//     this.notifications.complete();

//   }

// }

import { Component } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Component({
  selector: 'app-pub-sub',
  imports: [],
  templateUrl: './pub-sub.html',
  styleUrl: './pub-sub.css'
})
export class PubSub {

  startObservable() {

    let subject = new BehaviorSubject<number>(0);

    subject.subscribe(value => {
      console.log('Subscriber 1:', value);
    });

    subject.next(10);
    subject.next(20);

    subject.subscribe(value => {
      console.log('Subscriber 2:', value);
    });

    subject.next(30);
    subject.next(40);

    subject.complete();

  }

}