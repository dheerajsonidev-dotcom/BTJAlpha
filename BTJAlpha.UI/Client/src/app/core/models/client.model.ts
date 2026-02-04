export interface CreateAddress {
    street: string;
    area: string;
    city: string;
    state: string;
    country: string;
    pincode: number;
}
export enum MeetingStatus {
  Scheduled = 0,
  Completed = 1,
  Cancelled = 2,
  NeedsRescheduling = 3
}

export interface Client {
    id?: string | null;        // Guid?
    name: string;              // required
    company?: string | null;
    phoneNumber?: string | null;
    email?: string | null;

    address: CreateAddress;
}
export interface Meeting {
    id?: string |null;                      // Guid
  projectId?: string | null;        // Guid?
  clientId?: string | null;         // Guid?

  title: string;

  meetingSummary?: string | null;
  nextSteps?: string | null;

  // meetingType: string;              // "Client", "Internal", etc.

  meetingDate: string;              // ISO date string from API

  location?: string | null;
  // meetingLink?: string | null;

  status: MeetingStatus;             // enum number

  requiresFollowUp: boolean;
  suggestedFollowUpDate?: string | null;

  participants: string;
}

export enum BillingType {
    Fixed = 0,
    TermBased = 1,
    Hourly = 2
}

export interface InvoiceItemModel {
  id?: string | null;        // Guid? (null for new items)
  service: string;
  detail: string;
  cost: number;
}

export interface InvoiceModel {
  id?: string | null; 
  clientId?: string | null;          // Guid
  projectId?: string | null;         // Guid

  issueDate: string |Date|null;         // ISO Date string
  dueDate?: string | null;   // Nullable Date

  invoiceItems: InvoiceItemModel[]|undefined;
}


export interface InvoiceItemResponse {
  invoiceId: string;   // Guid

  service: string;
  detail: string;
  cost: number;
}

export interface Project {
    id?: string | null;        // Guid?
    name: string;                         // required
    description?: string;                 // optional (default empty)
    startDate: string;                    // ISO date string
    estimatedCompletionDate?: string | null;
    totalContractValue: number;           // decimal → number
    billingType: BillingType;             // enum
    clientId?: string | null;
}// Guid → string
export interface InvoiceResponse {
  id: string;               // Guid
  name: string;
  service: string;

  issueDate: string;        // ISO Date string

  clientId: string;         // Guid
  clientName: string;

  projectId: string;        // Guid
  projectName: string;

  items: InvoiceItemResponse[];
}
