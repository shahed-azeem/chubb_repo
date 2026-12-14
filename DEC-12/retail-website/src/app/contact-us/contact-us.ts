import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-contact-us',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './contact-us.html'
})
export class ContactUs {
  contact = {
    name: '',
    email: '',
    message: ''
  };

  submitted = false;

  submitForm() {
    this.submitted = true;
    console.log('Form Submitted:', this.contact);
  }
}