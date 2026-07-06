import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { WishlistService } from '../../core/services/wishlist.service';
import { CartService } from '../../core/services/cart.service';
import { Product } from '../../core/models/product.model';

@Component({ selector: 'app-wishlist', standalone: true, imports: [CommonModule, RouterLink], templateUrl: './wishlist.component.html', styleUrl: './wishlist.component.scss' })
export class WishlistComponent implements OnInit {
  private wl = inject(WishlistService); private cart = inject(CartService);
  items = signal<Product[]>([]); loading = signal(true);
  ngOnInit() { this.wl.get().subscribe(r => { if (r.success) this.items.set(r.data); this.loading.set(false); }); }
  remove(p: Product) { this.wl.toggle(p.id).subscribe(() => this.items.set(this.items().filter(i => i.id !== p.id))); }
  moveToCart(p: Product) { this.cart.add({ productId: p.id, name: p.nameEn, price: p.price, tax: p.taxPercentage, quantity: 1, imageUrl: p.defaultImageUrl }); this.remove(p); }
}
