import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ProductService } from '../../core/services/product.service';
import { CartService } from '../../core/services/cart.service';
import { Product } from '../../core/models/product.model';
import { Category } from '../../core/models/category.model';

@Component({ selector: 'app-products', standalone: true, imports: [CommonModule, RouterLink, FormsModule], templateUrl: './products.component.html', styleUrl: './products.component.scss' })
export class ProductsComponent implements OnInit {
  private svc = inject(ProductService); private cart = inject(CartService); private route = inject(ActivatedRoute);
  all = signal<Product[]>([]); filtered = signal<Product[]>([]);
  categories = signal<Category[]>([]); loading = signal(true);
  selCat = signal(0); sortBy = signal('default');

  ngOnInit() {
    this.svc.getCategories().subscribe(r => { if (r.success) this.categories.set(r.data); });
    this.route.queryParams.subscribe(p => {
      const catId = p['category'] ? +p['category'] : 0;
      this.selCat.set(catId);
      this.load(catId);
    });
  }

  load(catId = 0) {
    this.loading.set(true);
    this.svc.getAll(catId || undefined).subscribe(r => {
      if (r.success) { this.all.set(r.data); this.applyFilters(); }
      this.loading.set(false);
    });
  }

  applyFilters() {
    let list = [...this.all()];
    if (this.sortBy() === 'price_asc') list.sort((a, b) => a.price - b.price);
    if (this.sortBy() === 'price_desc') list.sort((a, b) => b.price - a.price);
    if (this.sortBy() === 'rating') list.sort((a, b) => b.averageRating - a.averageRating);
    this.filtered.set(list);
  }

  selectCat(id: number) { this.selCat.set(id); this.load(id); }
  onSort(e: Event) { this.sortBy.set((e.target as HTMLSelectElement).value); this.applyFilters(); }
  addToCart(p: Product) { this.cart.add({ productId: p.id, name: p.nameEn, price: p.price, tax: p.taxPercentage, quantity: 1, imageUrl: p.defaultImageUrl }); }
}
