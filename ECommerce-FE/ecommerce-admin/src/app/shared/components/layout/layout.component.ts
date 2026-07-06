import { Component, inject, signal } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';

@Component({ selector: 'app-layout', standalone: true, imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive], templateUrl: './layout.component.html', styleUrl: './layout.component.scss' })
export class LayoutComponent {
  auth = inject(AuthService);
  open = signal(true);
  nav = [
    { label: 'Dashboard', icon: '📊', route: '/dashboard' },
    { label: 'Categories', icon: '🏷️', route: '/categories' },
    { label: 'Brands',     icon: '🎯', route: '/brands' },
    { label: 'Products',   icon: '📦', route: '/products' },
    { label: 'Orders',     icon: '🛒', route: '/orders' },
    { label: 'Customers',  icon: '👥', route: '/customers' },
  ];
}
