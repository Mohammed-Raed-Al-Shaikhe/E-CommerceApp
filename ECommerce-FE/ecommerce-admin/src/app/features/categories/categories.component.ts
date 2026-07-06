import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { CategoryService } from '../../core/services/category.service';
import { Category } from '../../core/models/category.model';

@Component({ selector: 'app-categories', standalone: true, imports: [CommonModule, ReactiveFormsModule], templateUrl: './categories.component.html', styleUrl: './categories.component.scss' })
export class CategoriesComponent implements OnInit {
  private svc = inject(CategoryService); private fb = inject(FormBuilder);
  items = signal<Category[]>([]); loading = signal(true); showModal = signal(false); editing = signal<Category | null>(null); saving = signal(false);
  form = this.fb.group({ nameEn: ['', Validators.required], nameAr: ['', Validators.required], descriptionEn: ['', Validators.required], descriptionAr: ['', Validators.required], imageUrl: [''], isActive: [true] });
  ngOnInit() { this.load(); }
  load() { this.loading.set(true); this.svc.getAll().subscribe(r => { if (r.success) this.items.set(r.data); this.loading.set(false); }); }
  openCreate() { this.editing.set(null); this.form.reset({ isActive: true }); this.showModal.set(true); }
  openEdit(item: Category) { this.editing.set(item); this.form.patchValue(item); this.showModal.set(true); }
  save() {
    if (this.form.invalid) return; this.saving.set(true);
    const req = this.editing() ? this.svc.update(this.editing()!.id, this.form.value as any) : this.svc.create(this.form.value as any);
    req.subscribe(r => { this.saving.set(false); if (r.success) { this.showModal.set(false); this.load(); } });
  }
  delete(id: number) { if (!confirm('Delete?')) return; this.svc.delete(id).subscribe(r => { if (r.success) this.load(); }); }
}
