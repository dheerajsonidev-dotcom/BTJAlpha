export enum MeetingStatus {
  Scheduled = 0,
  Completed = 1,
  Cancelled = 2,
  NeedsRescheduling = 3
}


export interface Meeting {
    id?: string |null;                      // Guid
  projectId?: string | null;        // Guid?
  clientId?: string | null;         // Guid?

  title: string;

  meetingSummary?: string | null;
  nextSteps?: string | null;

  meetingType: string;              // "Client", "Internal", etc.

  meetingDate: string;              // ISO date string from API

  location?: string | null;
  meetingLink?: string | null;

  status: MeetingStatus;             // enum number

  requiresFollowUp: boolean;
  suggestedFollowUpDate?: string | null;

  participants: string;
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

  issueDate: string;         // ISO Date string
  dueDate?: string | null;   // Nullable Date

  items: InvoiceItemModel[]|undefined;
}


export interface InvoiceItemResponse {
  invoiceId: string;   // Guid

  service: string;
  detail: string;
  cost: number;
}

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
