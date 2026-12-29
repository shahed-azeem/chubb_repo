1. What is NgRx?
NgRx is a reactive state management framework built specifically for Angular applications, combining the unidirectional data flow of Redux with the asynchronous power of RxJS streams. It serves as a single, immutable data hub that keeps UI components synchronized without passing inputs and outputs through multiple component layers.

Benefits:

Eliminates complex parent-child prop drilling.

Keeps application data strictly immutable and traceable.

Scales well for large, enterprise-level Angular projects.

Integrates seamlessly with the Redux DevTools for time-travel debugging.


2. What is an Action?
An Action is a plain object that acts as a message telling the Store that something happened in the application. Every action requires a unique type string and can optionally include a payload containing the data needed to update the state.

Examples: Add to Cart, Update Profile, Clear Filters, Fetch Orders.

Actions can be defined using createActionGroup() to keep related events organized together.

TypeScript
import { createActionGroup, emptyProps, props } from '@ngrx/store';

export const CartActions = createActionGroup({
  source: 'Cart Page',
  events: {
    'Add Item': props<{ productId: string; quantity: number }>(),
    'Remove Item': props<{ productId: string }>(),
    'Clear Cart': emptyProps(),
  },
});
3. What is a Reducer?
A Reducer is a deterministic function responsible for transitioning the state from one version to the next. Whenever an action is dispatched, the reducer checks the action type and produces a brand-new copy of the state object reflecting the change—never mutating the original object in place.

Created using createReducer() and on().

TypeScript
import { createReducer, on } from '@ngrx/store';
import { CartActions } from './cart.actions';

export const cartReducer = createReducer(
  initialCartState,
  on(CartActions.addItem, (state, { productId, quantity }) => ({
    ...state,
    items: [...state.items, { productId, quantity }],
  })),
  on(CartActions.clearCart, (state) => ({
    ...state,
    items: [],
  }))
);
4. What is an Effect?
An Effect acts as the bridge between the Store and the outside world. Because reducers must remain pure and synchronous, effects isolate tasks like HTTP requests, WebSocket listeners, local storage access, and browser navigation.

It watches the stream of dispatched actions, runs the async task, and emits a new action with either the success result or an error payload.

TypeScript
import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { catchError, map, switchMap, of } from 'rxjs';
import { OrderService } from './order.service';
import { OrderActions } from './order.actions';

@Injectable()
export class OrderEffects {
  private actions$ = inject(Actions);
  private orderService = inject(OrderService);

  loadOrders$ = createEffect(() =>
    this.actions$.pipe(
      ofType(OrderActions.loadOrders),
      switchMap(() =>
        this.orderService.fetchAll().pipe(
          map((orders) => OrderActions.loadOrdersSuccess({ orders })),
          catchError((error) =>
            of(OrderActions.loadOrdersFailure({ error: error.message }))
          )
        )
      )
    )
  );
}
5. What is State?
State is the snapshot of all data your application needs to render its UI and operate correctly at any given moment. Rather than scattering variables across individual components and services, NgRx organizes state into structured slices inside the Store, which components read reactively using selectors.

Typical examples of application state include:

Active theme settings (light or dark mode)

Search filters, pagination, and sort order

Cached API responses and loading flags

Error messages and toast notifications

TypeScript
export interface CartItem {
  productId: string;
  quantity: number;
}

export interface CartState {
  items: CartItem[];
  isLoading: boolean;
  error: string | null;
}

export const initialCartState: CartState = {
  items: [],
  isLoading: false,
  error: null,
};