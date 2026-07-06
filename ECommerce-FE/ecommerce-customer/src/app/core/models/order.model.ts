export enum OrderStatus { New = 1, Confirmed = 2, Cancelled = 3, Delivered = 4 }
export interface Order { id: number; orderNumber: string; orderDate: string; totalPrice: number; status: OrderStatus; statusName: string; deliveryCity: string; deliveryStreet: string; deliveryBuildingNumber: string; customerNotes?: string; items: OrderItem[]; }
export interface OrderItem { productId: number; productName: string; imageUrl?: string; unitPrice: number; taxPercentage: number; quantity: number; netPrice: number; }
