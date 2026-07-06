import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CustomerService } from '../../core/services/customer.service';
import { Customer } from '../../core/models/customer.model';

@Component({ selector: 'app-customers', standalone: true, imports: [CommonModule], templateUrl: './customers.component.html', styleUrl: './customers.component.scss' })
export class CustomersComponent implements OnInit {
  private svc = inject(CustomerService);
  customers = signal<Customer[]>([]); selected = signal<Customer | null>(null); loading = signal(true);
  ngOnInit() { this.load(); }
  load() { this.loading.set(true); this.svc.getAll().subscribe(r => { if (r.success) this.customers.set(r.data); this.loading.set(false); }); }
  view(c: Customer) { this.selected.set(c); }
  close() { this.selected.set(null); }
  toggleBan(c: Customer) { const req = c.isBanned ? this.svc.activate(c.id) : this.svc.ban(c.id); req.subscribe(r => { if (r.success) { this.close(); this.load(); } }); }
}
