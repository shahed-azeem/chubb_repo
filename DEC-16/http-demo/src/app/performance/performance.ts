import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UserService, User } from '../user-service';

@Component({
  selector: 'app-performance',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './performance.html'
})
export class PerformanceComponent implements OnInit {
  private userService = inject(UserService);
  users = signal<User[]>([]);

  ngOnInit(): void {
    this.userService.getUsers().subscribe((data) => this.users.set(data));
    this.userService.getUserById(1).subscribe();
    this.userService.createUser({ name: 'Shahed' }).subscribe();
  }
}