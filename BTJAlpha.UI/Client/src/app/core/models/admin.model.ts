export interface CreateAddress {
  street: string;
  area: string;
  city: string;
  state: string;
  country: string;
  pincode: number;
}

export interface Client {
  id?: string | null;        // Guid?
  name: string;              // required
  company?: string | null;
  phoneNumber?: string | null;
  email?: string | null;

  address: CreateAddress;
}

export enum BillingType {
  Fixed = 0,
  TermBased = 1,
  Hourly = 2
}

export interface Project {
  id?: string | null;        // Guid?
  name: string;                         // required
  description?: string;                 // optional (default empty)
  startDate: string;                    // ISO date string
  estimatedCompletionDate?: string | null;
  totalContractValue: number;           // decimal → number
  billingType: BillingType;             // enum
  clientId?: string | null;                     // Guid → string
}
