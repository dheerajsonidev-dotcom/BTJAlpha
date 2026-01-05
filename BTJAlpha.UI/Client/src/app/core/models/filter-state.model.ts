export interface ProductFilterState {
  pageSize: number;
  page: any;
  categoryIds: number[];
  brandIds: number[];
  colorIds: number[];
  fabricIds: number[];
  sizeIds: number[];
  minPrice: number;
  maxPrice: number;
  minDiscount: number;
  gender: string | null;
  sortBy: string;
}