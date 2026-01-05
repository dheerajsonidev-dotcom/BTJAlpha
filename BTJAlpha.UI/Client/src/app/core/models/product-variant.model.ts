export interface ProductVariant {
  id: number;
  uid: string;
  productId: number;
  colorId: number;
  sizeId: number;
  price: number;
  mrp: number;
  stockQuantity: number;
}