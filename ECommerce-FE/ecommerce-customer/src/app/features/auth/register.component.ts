import { Component, inject, signal } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';

@Component({ selector: 'app-register', standalone: true, imports: [CommonModule, ReactiveFormsModule, RouterLink], templateUrl: './register.component.html', styleUrl: './login.component.scss' })
export class RegisterComponent {
  private fb = inject(FormBuilder); private auth = inject(AuthService); private router = inject(Router);
  form = this.fb.group({ firstName: ['', Validators.required], lastName: ['', Validators.required], email: ['', [Validators.required, Validators.email]], phoneNumber: ['', Validators.required], password: ['', [Validators.required, Validators.minLength(8)]] });
  loading = signal(false); error = signal(''); success = signal('');
  submit() {
    if (this.form.invalid) return; this.loading.set(true); this.error.set('');
    this.auth.register(this.form.value as any).subscribe({ next: r => { this.loading.set(false); if (r.success) this.router.navigate(['/auth/login']); else this.error.set(r.message); }, error: () => { this.loading.set(false); this.error.set('Registration failed.'); } });
  }
}
