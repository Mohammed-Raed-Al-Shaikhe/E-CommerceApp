import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { CartService } from '../../core/services/cart.service';
import { Product } from '../../core/models/product.model';

@Component({ selector: 'app-search', standalone: true, imports: [CommonModule, RouterLink], templateUrl: './search.component.html', styleUrl: './search.component.scss' })
export class SearchComponent implements OnInit {
  private svc = inject(ProductService); private cart = inject(CartService); private route = inject(ActivatedRoute);
  results = signal<Product[]>([]); keyword = signal(''); loading = signal(true);
  ngOnInit() { this.route.queryParams.subscribe(p => { this.keyword.set(p['q'] ?? ''); if (this.keyword()) { this.svc.search(this.keyword()).subscribe(r => { if (r.success) this.results.set(r.data); this.loading.set(false); }); } else this.loading.set(false); }); }
  addToCart(p: Product) { this.cart.add({ productId: p.id, name: p.nameEn, price: p.price, tax: p.taxPercentage, quantity: 1, imageUrl: p.defaultImageUrl }); }
}
