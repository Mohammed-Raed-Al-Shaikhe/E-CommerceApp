import { Injectable, signal, computed } from '@angular/core';
import { CartItem } from '../models/cart.model';

@Injectable({ providedIn: 'root' })
export class CartService {
  items = signal<CartItem[]>([]);
  totalItems = computed(() => this.items().reduce((s, i) => s + i.quantity, 0));
  totalPrice = computed(() => this.items().reduce((s, i) => s + i.price * i.quantity, 0));
  totalWithTax = computed(() => this.items().reduce((s, i) => s + (i.price + i.price * i.tax / 100) * i.quantity, 0));
  add(item: CartItem) { const cur = this.items(); const ex = cur.find(i => i.productId === item.productId); ex ? this.items.set(cur.map(i => i.productId === item.productId ? { ...i, quantity: i.quantity + item.quantity } : i)) : this.items.set([...cur, item]); }
  remove(id: number) { this.items.set(this.items().filter(i => i.productId !== id)); }
  updateQty(id: number, qty: number) { if (qty <= 0) { this.remove(id); return; } this.items.set(this.items().map(i => i.productId === id ? { ...i, quantity: qty } : i)); }
  clear() { this.items.set([]); }
}
