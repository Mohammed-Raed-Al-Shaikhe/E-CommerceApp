export interface Brand { id: number; nameEn: string; nameAr: string; imageUrl?: string; isActive: boolean; productCount: number; }
export interface CreateBrandRequest { nameEn: string; nameAr: string; imageUrl?: string; isActive: boolean; }
