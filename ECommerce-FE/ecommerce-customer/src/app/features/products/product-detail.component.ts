import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { CartService } from '../../core/services/cart.service';
import { WishlistService } from '../../core/services/wishlist.service';
import { AuthService } from '../../core/services/auth.service';
import { Product, Review } from '../../core/models/product.model';
import { StarsPipe } from '../../shared/pipes/stars.pipe';

@Component({ selector: 'app-product-detail', standalone: true, imports: [CommonModule, RouterLink, StarsPipe], templateUrl: './product-detail.component.html', styleUrl: './product-detail.component.scss' })
export class ProductDetailComponent implements OnInit {
  private route = inject(ActivatedRoute); private svc = inject(ProductService);
  private cart = inject(CartService); private wl = inject(WishlistService); private auth = inject(AuthService);
  product = signal<Product | null>(null); reviews = signal<Review[]>([]); related = signal<Product[]>([]);
  selectedImg = signal(''); qty = signal(1);

  ngOnInit() {
    this.route.params.subscribe(p => {
      const id = +p['id'];
      this.svc.getById(id).subscribe(r => { if (r.success) { this.product.set(r.data); this.selectedImg.set(r.data.defaultImageUrl ?? r.data.imageUrls[0] ?? ''); } });
      this.svc.getReviews(id).subscribe(r => { if (r.success) this.reviews.set(r.data); });
      this.svc.getRelated(id).subscribe(r => { if (r.success) this.related.set(r.data); });
    });
  }

  addToCart() { const p = this.product(); if (p) this.cart.add({ productId: p.id, name: p.nameEn, price: p.price, tax: p.taxPercentage, quantity: this.qty(), imageUrl: p.defaultImageUrl }); }
  toggleWishlist() { const p = this.product(); if (!p || !this.auth.isLoggedIn()) return; this.wl.toggle(p.id).subscribe(() => this.svc.getById(p.id).subscribe(r => { if (r.success) this.product.set(r.data); })); }
}
