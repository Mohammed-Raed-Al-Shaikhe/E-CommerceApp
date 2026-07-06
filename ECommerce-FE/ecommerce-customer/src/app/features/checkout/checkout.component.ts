import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CartService } from '../../core/services/cart.service';
import { OrderService } from '../../core/services/order.service';

@Component({ selector: 'app-checkout', standalone: true, imports: [CommonModule, ReactiveFormsModule], templateUrl: './checkout.component.html', styleUrl: './checkout.component.scss' })
export class CheckoutComponent {
  private fb = inject(FormBuilder); private cart = inject(CartService); private orderSvc = inject(OrderService); private router = inject(Router);
  form = this.fb.group({ city: ['', Validators.required], street: ['', Validators.required], buildingNumber: ['', Validators.required], notes: [''] });
  loading = signal(false); error = signal('');

  get items() { return this.cart.items(); }
  get total() { return this.cart.totalWithTax(); }

  place() {
    if (this.form.invalid || this.items.length === 0) return;
    this.loading.set(true); this.error.set('');
    const v = this.form.value;
    const payload = { deliveryCity: v.city, deliveryStreet: v.street, deliveryBuildingNumber: v.buildingNumber, customerNotes: v.notes, items: this.items.map(i => ({ productId: i.productId, quantity: i.quantity })) };
    this.orderSvc.place(payload).subscribe({ next: r => { this.loading.set(false); if (r.success) { this.cart.clear(); this.router.navigate(['/orders']); } else this.error.set(r.message); }, error: () => { this.loading.set(false); this.error.set('Failed to place order.'); } });
  }
}
