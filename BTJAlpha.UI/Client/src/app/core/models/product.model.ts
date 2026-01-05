export interface Brand {
  id: number;
  uid: string;
  name: string;
  slug: string;
  logoUrl: string;
  isActive: boolean;
}

export interface Category {
  id: number;
  uid: string;
  name: string;
  slug: string;
  imageUrl: string;
  parentId?: number | null;
  subCategories?: Category[];
}

export interface Color {
  id: number;
  uid: string;
  name: string;
  hexCode: string;
  isActive:boolean;
}

export interface Fabric {
  id: number;
  uid: string;
  name: string;
  description: string;
}

export interface Size {
  id: number;
  uid: string;
  name: string;
  sortOrder: number;
  sizeType: string;
}

export interface ProductImage {
  productId: number;
  imageUrl: string;
  position: number;
  altText: string;
  isPrimary: boolean;
}

// export interface ProductVariant {
//   id: number;
//   uid: string;
//   productId: number;
//   colorId: number;
//   sizeId: number;
//   price: number;
//   mrp: number;
//   stockQuantity: number;
// }

// export interface Product {
//   id: number;
//   uid: string;
//   name: string;
//   slug: string;
//   description: string;
//   isActive: boolean;
//   gender: string;
//   brandId: number;
//   brandName: string;
//   categoryId: number;
//     categoryName: string;
//   fabricId: number;
//   fabricName: string;
//   images?: ProductImage[];
//   variants?: ProductVariant[];
// }

export interface Product {
  id: number;
  uid: string;
  name: string;
  slug: string;
  description: string;
  isActive: boolean;
  gender: string;
  // brand:Brand;
  brandId: number;
  // category:Category
  categoryId: number;
  // fabric:Fabric;
  fabricId?: number;

  variants: ProductVariant[];
}

export interface ProductVariant {
  id?: number;
  colorId: number;
  sizeId: number;
  price: number;
  mrp: number;
  stockQuantity: number;
}
