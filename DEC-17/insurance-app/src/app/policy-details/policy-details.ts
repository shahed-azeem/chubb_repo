import { Component, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-policy-details',
  standalone: true,
  imports: [RouterLink, CurrencyPipe],
  templateUrl: './policy-details.html',
})
export class PolicyDetails {
  policyId = signal<number>(0);

  policies = [
    { id: 1, name: 'Health Shield Plan', premium: 5000, coverage: 500000, duration: '1 Year' },
    { id: 2, name: 'Term Life Plan', premium: 8000, coverage: 2000000, duration: '20 Years' },
    { id: 3, name: 'Motor Care Plan', premium: 3500, coverage: 300000, duration: '1 Year' },
  ];

  selectedPolicy = signal<any>(null);

  constructor(private route: ActivatedRoute) {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.policyId.set(id);
    const found = this.policies.find((p) => p.id === id) || null;
    this.selectedPolicy.set(found);
  }
}