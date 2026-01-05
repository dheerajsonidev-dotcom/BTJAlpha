export interface Product1 {
  id:string;
  // uid:string;
  name:string;
  slug:string;
  description:string;
  isactive:boolean;
  gender:string;
  img: string;
  imgs: string[];
  brandid: string;
  brand: string;
  category: string;
  categoryid: string;
  fabric: string;
  fabricid: string;
  variant: string;
}


interface ProductVariant {
  uid: string;
  productId: number;
  colorId: number;
  sizeId: number;
  sku: string;
  price: number;
  mrp: number;
  stockQuantity: number;
}

export interface Pdt {
  uid: string;
  id: string;
  name: string;
  slug: string;
  description: string;
  isActive: boolean;
  gender: string;
  brandId: number;
  brand:string;
  categoryId: number;
  category: string;
  fabricId?: number;
  fabric?: string;
  images: string[];
  variants: ProductVariant[];
}