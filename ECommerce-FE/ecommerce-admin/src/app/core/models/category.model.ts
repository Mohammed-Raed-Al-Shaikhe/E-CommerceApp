export interface Category { id: number; nameEn: string; nameAr: string; descriptionEn: string; descriptionAr: string; imageUrl?: string; isActive: boolean; productCount: number; }
export interface CreateCategoryRequest { nameEn: string; nameAr: string; descriptionEn: string; descriptionAr: string; imageUrl?: string; isActive: boolean; }
