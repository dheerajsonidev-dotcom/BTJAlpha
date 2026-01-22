import { CommonModule } from '@angular/common';
import { Component, Input, Output, EventEmitter, inject, ChangeDetectorRef, SimpleChanges } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { ConfirmationService, MessageService } from 'primeng/api';
import { MeetingService } from '../../../../core/services/meeting.srvice';
import { PagingRequestModel } from '../../../../core/models/PagingRequestModel.models';
import { Router } from '@angular/router';
import { Meeting } from '../../../../core/models/client.model';
// import { EventEmitter } from 'stream';


export function followUpAfterMeetingValidator(
  control: AbstractControl
): ValidationErrors | null {
  const meetingDate = control.get('meetingDate')?.value;
  const followUpDate = control.get('suggestedFollowUpDate')?.value;

  if (!meetingDate || !followUpDate) return null;

  const meeting = new Date(meetingDate);
  const followUp = new Date(followUpDate);

  meeting.setHours(0, 0, 0, 0);
  followUp.setHours(0, 0, 0, 0);

  return followUp > meeting
    ? null
    : { followUpBeforeMeeting: true };
}


@Component({
  selector: 'app-add-meeting',
  imports: [ReactiveFormsModule, CommonModule, ButtonModule],
  providers: [
    ConfirmationService, // ✅ FIX
    MessageService, // ✅ FIX
  ],
  templateUrl: './add-meeting.html',
  styleUrl: './add-meeting.scss',
})
export class AddMeeting {
  meetingSerivce = inject(MeetingService);
  private cdr = inject(ChangeDetectorRef);
  private confirm = inject(ConfirmationService);
  private toast = inject(MessageService);
  private router = inject(Router);
  clients1: any;
  loading = false;

  // Pagination
  pageIndex = 0;
  pageSize = 10;
  totalRecords = 0;
  // Pagination + filter state
  pagingRequest: PagingRequestModel = {
    pageNumber: 1,
    pageSize: 10,
  };

  // private fb = inject(FormBuilder);
  // private meetingService = inject(meetingService);
  @Input() meetingData: any | null = null;
  @Input() clientId: any | null = null;
  @Input() projectId: any | null = null;
  @Input() isEdit = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();

  meetingForm: FormGroup;

  // Dummy dropdown data
  // clients = [
  //   { id: 'c1', name: 'ABC Company' },
  //   { id: 'c2', name: 'XYZ Seller' },
  // ];

  // projects = [
  //   { id: 'p1', clientId: 'c1', name: 'Invoice System' },
  //   { id: 'p2', clientId: 'c1', name: 'Admin Dashboard' },
  //   { id: 'p3', clientId: 'c2', name: 'E-commerce App' },
  // ];

  filteredProjects: any[] = [];

  // Grid data (Meeting entity based)
  // meetings = [
  //   {
  //     title: 'Invoice Review',
  //     client: 'ABC Company',
  //     project: 'Invoice System',
  //     meetingType: 'Invoice',
  //     meetingDate: '2026-01-16',
  //     status: 'Scheduled',
  //     participants: 'Client, Accounts',
  //   },
  //   {
  //     title: 'Payment Follow-up',
  //     client: 'XYZ Seller',
  //     project: 'E-commerce App',
  //     meetingType: 'Payment',
  //     meetingDate: '2026-01-18',
  //     status: 'Pending',
  //     participants: 'Finance Team',
  //   },
  // ];

  constructor(private fb: FormBuilder) {
    this.meetingForm = this.fb.group({
      id: [null],
      clientId: [null],
      projectId: [null],
      title: ['', Validators.required],
      // meetingType: ['Client', Validators.required],
      meetingDate: ['', Validators.required],
      suggestedFollowUpDate: ['', Validators.required],
      location: [''],
      // meetingLink: [''],
      meetingSummary: [''],
      nextSteps: [''],
      status: ['Scheduled'],
      participants: ['', Validators.required],
      requiresFollowUp: [false],
      
    },
  {
      validators: [followUpAfterMeetingValidator]
    });
  }
ngOnInit() {
  this.meetingForm.get('meetingDate')?.valueChanges.subscribe(() => {
    this.meetingForm
      .get('suggestedFollowUpDate')
      ?.updateValueAndValidity();
  });
}


  // onClientChange(clientId: string) {
  //   this.filteredProjects = this.projects.filter(p => p.clientId === clientId);
  //   this.meetingForm.patchValue({ projectId: '' });

  // }

  // submit() {
  //   if (this.meetingForm.invalid) {
  //     this.meetingForm.markAllAsTouched();
  //     return;
  //   }

  //   console.log('Meeting payload:', this.meetingForm.value);
  // }

  // get pendingMeetingsCount(): number {
  //   return this.meetings.filter((m) => m.status === 'Pending').length;
  // }

  onClientChange(event: Event) {
    const select = event.target as HTMLSelectElement;
    const clientId = select.value;

    // this.filteredProjects = this.projects.filter((p) => p.clientId === clientId);

    this.meetingForm.patchValue({ projectId: '' });
  }

  get f() {
    return this.meetingForm.controls;
  }




ngOnChanges(changes: SimpleChanges): void {
  if (changes['meetingData'] && this.meetingData && this.isEdit) {
    debugger
    this.patchMeetingForm(this.meetingData);
  }
}

patchMeetingForm(data: any) {
  this.meetingForm.patchValue({
    id: data.id,
    clientId: this.clientId,
    projectId: this.projectId,
    title: data.title,
    // meetingType: data.meetingType,
    meetingDate: this.toDateInput(data.meetingDate),
    suggestedFollowUpDate: this.toDateInput(data.suggestedFollowUpDate),
    location: data.location,
    // meetingLink: data.meetingLink,
    meetingSummary: data.meetingSummary,
    nextSteps: data.nextSteps,
    status: this.mapStatus(data.status), // enum number
    participants: data.participants,
    requiresFollowUp: data.requiresFollowUp,
  });
};

 mapStatus(value: number): string | null {
  switch (value) {
    case 0: return 'Scheduled';
    case 1: return 'Completed';
    case 2: return 'Cancelled';
    case 3: return 'NeedsRescheduling';
    default: return '-';
  }
};
//  mapMeetingType(value: string): string | null {
//   switch (value) {
//     case 'Client': return 'Client';
//     case 'Internal': return 'Internal';
//     case 'Vendor': return 'Vendor';
//     case 'Invoice': return 'Invoice';
//     case 'Payment': return 'Payment';
//     case 'Review': return 'Review';
//     default: return null;
//   }
// };

toDateInput(value: string | null): string | null {
  if (!value) return null;
  return value.split('T')[0]; // "2026-01-30"
};


  submit() {
    debugger;
    if (this.meetingForm.invalid) {
      this.meetingForm.markAllAsTouched();
      return;
    }

    this.loading = true;

    // Ensure hex code has # prefix before sending to API
    const val = this.meetingForm.value;

    const payload : Meeting = {
      id: val.id,
      clientId: this.clientId,
      projectId: this.projectId,
      title: val.title,
      meetingDate: val.meetingDate,
      meetingType: val.meetingType,
      suggestedFollowUpDate: val.requiresFollowUp ? val.suggestedFollowUpDate : null,
      location: val.location,
      meetingLink: val.meetingLink,
      meetingSummary: val.meetingSummary,
      nextSteps: val.nextSteps,
      status: val.status, // enum number
      participants: val.participants,
      requiresFollowUp: val.requiresFollowUp,
    };

    debugger
    // if (payload.hexCode && !payload.hexCode.startsWith('#')) {
    //   payload.hexCode = '#' + payload.hexCode;
    // }

    const request$ = this.isEdit
      ? this.meetingSerivce.update(payload)
      : this.meetingSerivce.create(payload);

    request$.subscribe({
      next: () => {
        this.toast.add({
          severity: 'success',
          summary: 'Success',
          detail: `Invoice ${this.isEdit ? 'updated' : 'created'} successfully`,
        });
        this.saved.emit();
        this.close(); // Close drawer handled by parent via event
      },
      error: (err) => {
        console.error(err);
        this.toast.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to save invoice',
        });
        this.loading = false;
      },
    });
  }

  close() {
    this.meetingForm.reset();
    this.closed.emit();
  }
}
