import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { EmployeeForm } from './employee-form/employee-form';
@Component({
  imports: [RouterOutlet, EmployeeForm],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('forms-demo');
}
