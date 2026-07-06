import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../core/services/order.service';
import { Order, OrderStatus } from '../../core/models/order.model';

@Component({ selector: 'app-orders', standalone: true, imports: [CommonModule], templateUrl: './orders.component.html', styleUrl: './orders.component.scss' })
export class OrdersComponent implements OnInit {
  private svc = inject(OrderService);
  orders = signal<Order[]>([]); selected = signal<Order | null>(null); loading = signal(true);
  statusColors: Record<number, string> = { 1: 'orange', 2: 'blue', 3: 'red', 4: 'green' };
  ngOnInit() { this.svc.getMyOrders().subscribe(r => { if (r.success) this.orders.set(r.data); this.loading.set(false); }); }
}
