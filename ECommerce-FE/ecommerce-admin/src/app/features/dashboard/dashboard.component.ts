import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardService } from '../../core/services/dashboard.service';
import { SalesDashboard, ProductsDashboard } from '../../core/models/dashboard.model';

@Component({ selector: 'app-dashboard', standalone: true, imports: [CommonModule], templateUrl: './dashboard.component.html', styleUrl: './dashboard.component.scss' })
export class DashboardComponent implements OnInit {
  private svc = inject(DashboardService);
  sales = signal<SalesDashboard | null>(null);
  products = signal<ProductsDashboard | null>(null);
  loading = signal(true);

  ngOnInit() {
    this.svc.getSales().subscribe(r => { if (r.success) this.sales.set(r.data); });
    this.svc.getProducts().subscribe(r => { if (r.success) this.products.set(r.data); this.loading.set(false); });
  }

  get totalRevenue() { return this.sales()?.monthlySales?.reduce((s, d) => s + d.total, 0) ?? 0; }
  get totalOrders() { return this.sales()?.monthlyOrders?.reduce((s, d) => s + d.count, 0) ?? 0; }
  get activeCount() { return this.sales()?.activeOrders?.reduce((s, d) => s + d.count, 0) ?? 0; }
  get maxDaily() { return Math.max(...(this.sales()?.dailySales?.map(d => d.total) ?? [1]), 1); }
}
