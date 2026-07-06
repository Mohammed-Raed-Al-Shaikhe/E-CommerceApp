import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { CartService } from '../../../core/services/cart.service';

@Component({ selector: 'app-navbar', standalone: true, imports: [CommonModule, RouterLink, RouterLinkActive, FormsModule], templateUrl: './navbar.component.html', styleUrl: './navbar.component.scss' })
export class NavbarComponent {
  auth = inject(AuthService); cart = inject(CartService); private router = inject(Router);
  searchTerm = signal('');
  search() { if (this.searchTerm().trim()) { this.router.navigate(['/search'], { queryParams: { q: this.searchTerm() } }); } }
}
