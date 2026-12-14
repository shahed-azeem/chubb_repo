import { Component } from '@angular/core';
import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-address-management',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './address-management.html',
  styleUrl: './address-management.css'
})
export class AddressManagement {
  customerForm: FormGroup;
  maxAddresses = 5;
  submittedData: any = null;

  constructor(private fb: FormBuilder) {
    this.customerForm = this.fb.group({
      customerName: ['', Validators.required],
      mobileNumber: ['', [Validators.required, Validators.pattern('^[0-9]{10}$')]],
      addresses: this.fb.array([
        this.fb.control('', Validators.required),
        this.fb.control('', Validators.required)
      ])
    });
  }

  get addresses(): FormArray {
    return this.customerForm.get('addresses') as FormArray;
  }

  addAddress() {
    if (this.addresses.length < this.maxAddresses) {
      this.addresses.push(this.fb.control('', Validators.required));
    }
  }

  removeAddress(index: number) {
    this.addresses.removeAt(index);
  }

  clearAllAddresses() {
    this.addresses.clear();
  }

  onSubmit() {
    if (this.customerForm.valid) {
      this.submittedData = this.customerForm.value;
      console.log('Submitted:', this.submittedData);
    } else {
      this.customerForm.markAllAsTouched();
    }
  }

  onReset() {
    this.submittedData = null;
    this.addresses.clear();
    this.addresses.push(this.fb.control('', Validators.required));
    this.customerForm.reset({
      customerName: '',
      mobileNumber: ''
    });
  }
}