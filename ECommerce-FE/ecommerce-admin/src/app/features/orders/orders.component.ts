import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../core/services/order.service';
import { Order, OrderStatus } from '../../core/models/order.model';

@Component({ selector: 'app-orders', standalone: true, imports: [CommonModule], templateUrl: './orders.component.html', styleUrl: './orders.component.scss' })
export class OrdersComponent implements OnInit {
  private svc = inject(OrderService);
  orders = signal<Order[]>([]); selected = signal<Order | null>(null); loading = signal(true);
  OrderStatus = OrderStatus;
  statusColors: Record<number, string> = { 1: 'orange', 2: 'blue', 3: 'red', 4: 'green' };
  ngOnInit() { this.load(); }
  load() { this.loading.set(true); this.svc.getAll().subscribe(r => { if (r.success) this.orders.set(r.data); this.loading.set(false); }); }
  view(o: Order) { this.selected.set(o); }
  close() { this.selected.set(null); }
  confirm(id: number) { this.svc.updateStatus(id, OrderStatus.Confirmed).subscribe(r => { if (r.success) { this.close(); this.load(); } }); }
  deliver(id: number) { this.svc.updateStatus(id, OrderStatus.Delivered).subscribe(r => { if (r.success) { this.close(); this.load(); } }); }
  cancel(id: number) { if (!confirm('Cancel order?')) return; this.svc.cancel(id).subscribe(r => { if (r.success) { this.close(); this.load(); } }); }
  removeItem(orderId: number, productId: number) { if (!confirm('Remove item?')) return; this.svc.removeItem(orderId, productId).subscribe(r => { if (r.success) this.svc.getById(orderId).subscribe(res => { if (res.success) this.selected.set(res.data); }); }); }
}
