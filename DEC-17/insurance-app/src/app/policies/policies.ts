import { Component } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-policies',
  standalone: true,
  imports: [RouterLink, CurrencyPipe],
  templateUrl: './policies.html',
})
export class Policies {
  policies = [
    { id: 1, name: 'Health Shield Plan', premium: 5000, coverage: 500000 },
    { id: 2, name: 'Term Life Plan', premium: 8000, coverage: 2000000 },
    { id: 3, name: 'Motor Care Plan', premium: 3500, coverage: 300000 },
  ];
}