import { Component } from '@angular/core';
import { JsonPipe } from '@angular/common';
import {
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  FormArray,
  Validators
} from '@angular/forms';

@Component({
  selector: 'app-employee-work',
  standalone: true,
  imports: [ReactiveFormsModule, JsonPipe],
  templateUrl: './employee-work.html',
  styleUrl: './employee-work.css'
})
export class EmployeeWork {
  submitted = false;

  employeeForm = new FormGroup({
    name: new FormControl('', [
      Validators.required,
      Validators.minLength(3)
    ]),
    email: new FormControl('', [
      Validators.required,
      Validators.email
    ]),
    experience: new FormArray([
      this.createExperienceGroup()
    ])
  });

  get experience(): FormArray {
    return this.employeeForm.get('experience') as FormArray;
  }

  createExperienceGroup(): FormGroup {
    return new FormGroup({
      companyName: new FormControl('', [Validators.required]),
      designation: new FormControl('', [Validators.required]),
      yearsofexperience: new FormControl<number>(0, [Validators.required, Validators.min(0)]),
      prevsalary: new FormControl<number>(0, [Validators.required, Validators.min(0)])
    });
  }

  addExperience() {
    this.experience.push(this.createExperienceGroup());
  }

  removeExperience(index: number) {
    this.experience.removeAt(index);
  }

  submitForm() {
    if (this.employeeForm.valid) {
      console.log(this.employeeForm.value);
      this.submitted = true;
    }
  }

  getCompaniesCount(): number {
    return this.experience.controls.length;
  }

  totalExperience(): number {
    return this.experience.controls.reduce((total, control) => {
      const years = Number(control.get('yearsofexperience')?.value) || 0;
      return total + years;
    }, 0);
  }

  resetForm() {
    this.employeeForm.reset();
    this.submitted = false;
  }
}