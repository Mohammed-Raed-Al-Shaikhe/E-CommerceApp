import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { ProductService } from '../../core/services/product.service';
import { CategoryService } from '../../core/services/category.service';
import { BrandService } from '../../core/services/brand.service';
import { Product } from '../../core/models/product.model';
import { Category } from '../../core/models/category.model';
import { Brand } from '../../core/models/brand.model';

@Component({ selector: 'app-products', standalone: true, imports: [CommonModule, ReactiveFormsModule], templateUrl: './products.component.html', styleUrl: './products.component.scss' })
export class ProductsComponent implements OnInit {
  private svc = inject(ProductService);
  private catSvc = inject(CategoryService);
  private brandSvc = inject(BrandService);
  private fb = inject(FormBuilder);

  items = signal<Product[]>([]);
  categories = signal<Category[]>([]);
  brands = signal<Brand[]>([]);
  loading = signal(true);
  showModal = signal(false);
  editing = signal<Product | null>(null);
  saving = signal(false);

  form = this.fb.group({
    nameEn: ['', Validators.required], nameAr: ['', Validators.required],
    descriptionEn: ['', Validators.required], descriptionAr: ['', Validators.required],
    price: [0, [Validators.required, Validators.min(0)]],
    taxPercentage: [0, [Validators.required, Validators.min(0)]],
    categoryId: [0, [Validators.required, Validators.min(1)]],
    brandId: [0, [Validators.required, Validators.min(1)]],
    isAvailable: [true], imageUrl: ['']
  });

  ngOnInit() {
    this.catSvc.getAll(true).subscribe(r => { if (r.success) this.categories.set(r.data); });
    this.brandSvc.getAll(true).subscribe(r => { if (r.success) this.brands.set(r.data); });
    this.load();
  }

  load() {
    this.loading.set(true);
    this.svc.getAll().subscribe(r => { if (r.success) this.items.set(r.data); this.loading.set(false); });
  }

  openCreate() { this.editing.set(null); this.form.reset({ isAvailable: true, price: 0, taxPercentage: 0, categoryId: 0, brandId: 0 }); this.showModal.set(true); }
  openEdit(item: Product) { this.editing.set(item); this.form.patchValue({ ...item, imageUrl: item.defaultImageUrl ?? '' }); this.showModal.set(true); }

  save() {
    if (this.form.invalid) return;
    this.saving.set(true);
    const v = this.form.value;
    const payload = { nameEn: v.nameEn!, nameAr: v.nameAr!, descriptionEn: v.descriptionEn!, descriptionAr: v.descriptionAr!, price: +v.price!, taxPercentage: +v.taxPercentage!, categoryId: +v.categoryId!, brandId: +v.brandId!, isAvailable: !!v.isAvailable, images: v.imageUrl ? [{ imageUrl: v.imageUrl, isDefault: true }] : [] };
    const req = this.editing() ? this.svc.update(this.editing()!.id, payload) : this.svc.create(payload);
    req.subscribe(r => { this.saving.set(false); if (r.success) { this.showModal.set(false); this.load(); } });
  }

  delete(id: number) { if (!confirm('Delete product?')) return; this.svc.delete(id).subscribe(r => { if (r.success) this.load(); }); }
}
