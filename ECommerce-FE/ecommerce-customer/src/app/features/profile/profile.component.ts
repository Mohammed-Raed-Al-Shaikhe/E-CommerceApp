import { Component, inject, signal, OnInit } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { CustomerService } from '../../core/services/customer.service';
import { AuthService } from '../../core/services/auth.service';
import { OrderService } from '../../core/services/order.service';
import { Order } from '../../core/models/order.model';

@Component({ selector: 'app-profile', standalone: true, imports: [CommonModule, ReactiveFormsModule], templateUrl: './profile.component.html', styleUrl: './profile.component.scss' })
export class ProfileComponent implements OnInit {
  private fb = inject(FormBuilder); private svc = inject(CustomerService);
  auth = inject(AuthService); private orderSvc = inject(OrderService);
  orders = signal<Order[]>([]);
  profileForm = this.fb.group({ firstName: ['', Validators.required], lastName: ['', Validators.required], phoneNumber: ['', Validators.required] });
  pwdForm = this.fb.group({ currentPassword: ['', Validators.required], newPassword: ['', [Validators.required, Validators.minLength(8)]] });
  addrForm = this.fb.group({ city: ['', Validators.required], street: ['', Validators.required], buildingNumber: ['', Validators.required], isDefault: [false] });
  msg = signal(''); addrMsg = signal('');

  ngOnInit() {
    const u = this.auth.currentUser();
    if (u) { const n = u.fullName.split(' '); this.profileForm.patchValue({ firstName: n[0], lastName: n.slice(1).join(' ') }); }
    this.orderSvc.getMyOrders().subscribe(r => { if (r.success) this.orders.set(r.data); });
  }

  saveProfile() { if (this.profileForm.invalid) return; this.svc.updateProfile(this.profileForm.value).subscribe(r => this.msg.set(r.success ? 'Profile updated!' : r.message)); }
  addAddress() { if (this.addrForm.invalid) return; this.svc.addAddress(this.addrForm.value).subscribe(r => { this.addrMsg.set(r.success ? 'Address added!' : r.message); if (r.success) this.addrForm.reset({ isDefault: false }); }); }
  statusColors: Record<number, string> = { 1: 'orange', 2: 'blue', 3: 'red', 4: 'green' };
}
