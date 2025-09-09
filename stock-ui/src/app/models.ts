export interface Unit { 
  code: string; 
  factor: number; 
}

export interface Product {
  productCode: number;
  productDescription: string;
  currentStock: number;
  units: Unit[];
}

export interface Movement {
  id: string;
  productCode: number;
  description: string;
  date: string;
  quantity: number;
  reversedFrom?: string | null;
  isReversing?: boolean;
}

export interface CreateMovementDto {
  productCode: number;
  description: string;
  date: string;
  quantity: number;
}
