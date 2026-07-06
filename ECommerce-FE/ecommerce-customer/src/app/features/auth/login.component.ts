import { Component, inject, signal } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';

@Component({ selector: 'app-login', standalone: true, imports: [CommonModule, ReactiveFormsModule, RouterLink], templateUrl: './login.component.html', styleUrl: './login.component.scss' })
export class LoginComponent {
  private fb = inject(FormBuilder); private auth = inject(AuthService); private router = inject(Router);
  form = this.fb.group({ email: ['', [Validators.required, Validators.email]], password: ['', Validators.required] });
  loading = signal(false); error = signal('');
  submit() {
    if (this.form.invalid) return; this.loading.set(true); this.error.set('');
    this.auth.login(this.form.value as any).subscribe({ next: r => { this.loading.set(false); if (r.success) this.router.navigate(['/']); else this.error.set(r.message); }, error: () => { this.loading.set(false); this.error.set('Login failed.'); } });
  }
}
