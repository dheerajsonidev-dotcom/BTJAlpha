import { CommonModule } from '@angular/common';
import { Component, Input, Output, EventEmitter, inject, ChangeDetectorRef, SimpleChanges } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { ConfirmationService, MessageService } from 'primeng/api';
import { MeetingService } from '../../../../core/services/meeting.srvice';
import { PagingRequestModel } from '../../../../core/models/PagingRequestModel.models';
import { Router } from '@angular/router';
import { Meeting } from '../../../../core/models/client.model';
import { ProjectService } from '../../../../core/services/project.service';
import { ClientService } from '../../../../core/services/client.service';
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
  imports: [ReactiveFormsModule, CommonModule, ButtonModule,FormsModule],
  providers: [
    ConfirmationService, // ✅ FIX
    MessageService, // ✅ FIX
  ],
  templateUrl: './add-meeting.html',
  styleUrl: './add-meeting.scss',
})
export class AddMeeting {
  meetingSerivce = inject(MeetingService);
  projectSerivce = inject(ProjectService);
  clientSerivce = inject(ClientService);
  private cdr = inject(ChangeDetectorRef);
  private confirm = inject(ConfirmationService);
  private toast = inject(MessageService);
  private router = inject(Router);
  clients1: any;
  clients: any;
  projects: any;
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
  selectedClientId: string | null = null;
  selectedProjectId: string | null = null;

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


  constructor(private fb: FormBuilder) {
    this.meetingForm = this.fb.group({
      id: [null],
      clientId: [null, Validators.required],
      projectId: [null, Validators.required],
      title: ['', Validators.required],
      // meetingType: ['Client', Validators.required],
      meetingDate: ['', Validators.required],
      suggestedFollowUpDate: [null],
      location: [''],
      // meetingLink: [''],
      meetingSummary: [''],
      nextSteps: [''],
      status: [0],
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
 this.loadClients();
// debugger
  this.meetingForm.get('clientId')!
    .valueChanges
    .subscribe(clientId => {

      console.log('Client changed:', clientId);

      // Reset project always
      this.meetingForm.patchValue({ projectId: null });
// debugger
      if (clientId) {
        this.loadProjects(clientId); // ✅ THIS LOADS PROJECTS
      } else {
        this.projects = [];
      }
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

  onClientChange(clientId: string | null) {
  if (clientId) {
    // reset project selection
    this.selectedProjectId = null;
    this.selectedClientId = clientId;
    // this.loadMeetings();
// debugger
    // load projects for selected client
    this.loadProjects(clientId);
  } else {
    // clear projects if client is deselected
    // this.loadMeetings();
    this.projects = [];
    this.selectedProjectId = null;
  }
}
onProjectChange(projectId: string | null) {
  if (projectId) {
    this.selectedProjectId = projectId;
    // this.loadMeetings();
  }
}
  // onClientChange(event: Event) {
  //   const select = event.target as HTMLSelectElement;
  //   const clientId = select.value;


  //   this.meetingForm.patchValue({ projectId: '' });
  // }

  get f() {
    return this.meetingForm.controls;
  }


ngOnChanges(changes: SimpleChanges): void {
  if (changes['meetingData'] && this.meetingData && this.isEdit) {
    // debugger
    this.patchMeetingForm(this.meetingData);
  }
}

patchMeetingForm(data: any) {
  this.meetingForm.patchValue({
    id: data.id,
    clientId: data.clientId,
    projectId: data.projectId,
    title: data.title,
    // meetingType: data.meetingType,
    meetingDate: this.toDateInput(data.meetingDate),
    suggestedFollowUpDate: this.toDateInput(data.suggestedFollowUpDate),
    location: data.location,
    // meetingLink: data.meetingLink,
    meetingSummary: data.meetingSummary,
    nextSteps: data.nextSteps,
    status: data.status, // enum number
    participants: data.participants,
    requiresFollowUp: data.requiresFollowUp,
  });

    // Load projects first, then patch projectId
  if (data.clientId) {
    this.loadProjects(data.clientId);

    setTimeout(() => {
      this.meetingForm.patchValue({
        projectId: data.projectId
      });
    });
  }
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

toDateInput(value: string | null): string | null {
  if (!value) return null;
  return value.split('T')[0]; // "2026-01-30"
};


  submit() {
    // debugger;
    if (this.meetingForm.invalid) {
      this.meetingForm.markAllAsTouched();
      return;
    }

    this.loading = true;

    // Ensure hex code has # prefix before sending to API
    const val = this.meetingForm.value;

    const payload : Meeting = {
      id: val.id,
      clientId: val.clientId,
      projectId: val.projectId,
      title: val.title,
      meetingDate: val.meetingDate,
      // meetingType: val.meetingType,
      suggestedFollowUpDate: val.requiresFollowUp ? val.suggestedFollowUpDate : null,
      location: val.location,
      // meetingLink: val.meetingLink,
      meetingSummary: val.meetingSummary,
      nextSteps: val.nextSteps,
      status: val.status, // enum number
      participants: val.participants,
      requiresFollowUp: val.requiresFollowUp,
    };

    // debugger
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


  //  * Load clients from API with pagination
  //  */
  loadClients(): void {
    this.loading = true;

    this.clientSerivce.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        // debugger;
        if (res.succeeded) {
          this.clients = res.data.data;
          this.totalRecords = res.totalRecords;
        }
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.toast.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to load colors',
        });
      },
    });
  }

  /**
   * Load projects from API with pagination
   */
  loadProjects( clientId:any): void {
    // debugger
    this.loading = true;
    this.pagingRequest.clientId = clientId;
    // debugger
    this.projectSerivce.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        // debugger;
        if (res.succeeded) {
          this.projects = res.data.data;
          this.totalRecords = res.totalRecords;
          // debugger
        }
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.toast.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to load colors',
        });
      },
    });
  }
  isInvalid(controlName: string): boolean {
  const control = this.meetingForm.get(controlName);
  return !!(control && control.invalid && (control.touched || control.dirty));
}

}
