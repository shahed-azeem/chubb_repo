// import { Service, inject } from '@angular/core';
// import { HttpClient } from '@angular/common/http';

// export interface User {
//   id: number;
//   name: string;
//   email: string;
//   phone: string;
//   website: string;
// }

// @Service()
// export class UserService {

//   private http = inject(HttpClient);

//   private apiUrl = 'https://jsonplaceholder.typicode.com/users';

//   getUsers() {

//     return this.http.get<User[]>(this.apiUrl);

//   }

// // }
// import { Service, inject } from '@angular/core';
// import { HttpClient } from '@angular/common/http';

// export interface User {
//   id: number;
//   name: string;
//   email: string;
//   phone: string;
//   website: string;
// }

// @Service()
// export class UserService {

//   private http = inject(HttpClient);

//   private apiUrl = 'https://jsonplaceholder.typicode.com/users';

//   getUsers() {
//     return this.http.get<User[]>(this.apiUrl);
//   }

//   getUserById(id: number) {
//     return this.http.get<User>(`${this.apiUrl}/${id}`);
//   }

//   addUser(user: Omit<User, 'id'>) {
//     return this.http.post<User>(this.apiUrl, user);
//   }

//   updateUser(id: number, user: User) {
//     return this.http.put<User>(
//       `${this.apiUrl}/${id}`, user
//     );
//   }

//   patchUser(id: number, user: Partial<User>) {
//     return this.http.patch<User>(
//       `${this.apiUrl}/${id}`, user
//     );
//   }

//   deleteUser(id: number) {
//     return this.http.delete(`${this.apiUrl}/${id}`);
//   }

// }

// import { Service, inject } from '@angular/core';
// import { HttpClient } from '@angular/common/http';

// export interface User {
//   id: number;
//   name: string;
//   email: string;
//   phone: string;
//   website: string;
// }

// @Service()
// export class UserService {

//   private http = inject(HttpClient);

//   private apiUrl = 'https://jsonplaceholder.typicode.com/users';

//   getUsers() {
//     return this.http.get<User[]>(this.apiUrl);
//   }

//   getUserById(id: number) {
//     return this.http.get<User>(`${this.apiUrl}/${id}`);
//   }

//   addUser(user: Omit<User, 'id'>) {
//     return this.http.post<User>(this.apiUrl, user);
//   }

//   updateUser(id: number, user: User) {
//     return this.http.put<User>(
//       `${this.apiUrl}/${id}`, user
//     );
//   }

//   patchUser(id: number, user: Partial<User>) {
//     return this.http.patch<User>(
//       `${this.apiUrl}/${id}`, user
//     );
//   }

//   deleteUser(id: number) {
//     return this.http.delete(`${this.apiUrl}/${id}`);
//   }

// }

import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface User {
  id?: number;
  name: string;
}

@Service()
export class UserService {
  private http = inject(HttpClient);
  private url = 'https://jsonplaceholder.typicode.com/users';

  getUsers(): Observable<User[]> {
    return this.http.get<User[]>(this.url);
  }

  getUserById(id: number): Observable<User> {
    return this.http.get<User>(`${this.url}/${id}`);
  }

  createUser(user: User): Observable<User> {
    return this.http.post<User>(this.url, user);
  }
}