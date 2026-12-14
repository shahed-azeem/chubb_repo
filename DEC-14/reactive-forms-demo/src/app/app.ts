import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ReactiveEmployee } from './reactive-employee/reactive-employee';
import { EmployeeSkills } from './employee-skills/employee-skills';
import { AddressManagement } from './address-management/address-management';
import { PurchaseOrder } from './purchase-order/purchase-order';
import { EmployeeWork } from './employee-work/employee-work';
@Component({
  imports: [RouterOutlet, EmployeeWork],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('reactive-forms-demo');
}
