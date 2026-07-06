import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { Product } from '../../core/models/product.model';
import { Category } from '../../core/models/category.model';

@Component({ selector: 'app-home', standalone: true, imports: [CommonModule, RouterLink], templateUrl: './home.component.html', styleUrl: './home.component.scss' })
export class HomeComponent implements OnInit {
  private svc = inject(ProductService);
  products = signal<Product[]>([]); categories = signal<Category[]>([]);
  ngOnInit() {
    this.svc.getCategories().subscribe(r => { if (r.success) this.categories.set(r.data); });
    this.svc.getAll().subscribe(r => { if (r.success) this.products.set(r.data.slice(0, 8)); });
  }
}
