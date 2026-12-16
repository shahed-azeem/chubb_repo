import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Users } from './users/users';
import { PostManagement } from './post-management/post-management';
import { UserSearch } from './user-search/user-search';
import { PerformanceComponent } from './performance/performance';

@Component({
  imports: [RouterOutlet,PerformanceComponent],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('http-demo');
}
