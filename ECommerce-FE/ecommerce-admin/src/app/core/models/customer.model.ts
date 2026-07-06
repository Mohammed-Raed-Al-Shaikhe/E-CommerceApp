export interface Customer { id: string; fullName: string; email: string; phoneNumber: string; isBanned: boolean; lastLoginAt?: string; lastOrderDate?: string; totalOrders: number; addresses: Address[]; }
export interface Address { id: number; city: string; street: string; buildingNumber: string; isDefault: boolean; }
