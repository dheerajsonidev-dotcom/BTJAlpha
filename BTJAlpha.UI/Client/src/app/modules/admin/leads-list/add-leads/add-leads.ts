import { CommonModule } from '@angular/common';
// import { Component } from '@angular/core';
import { Component, EventEmitter, Input, Output, inject, ChangeDetectorRef, SimpleChanges } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MessageService, ConfirmationService } from 'primeng/api';
import { LeadsService } from '../../../../core/services/leads.service';

@Component({
  selector: 'app-add-leads',
  imports: [CommonModule, ReactiveFormsModule],
   providers: [MessageService, ConfirmationService],
  templateUrl: './add-leads.html',
  styleUrl: './add-leads.scss',
})
export class AddLeads {
 private fb = inject(FormBuilder);
  private leadService = inject(LeadsService);
  private toast = inject(MessageService);
  private cdr = inject(ChangeDetectorRef);

  @Input() leadData: any | null = null;
  @Input() isEdit = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();

  loading = false;

  leadForm: FormGroup = this.fb.group({
    id: [null],
    companyName: ['', Validators.required],
    contactName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    phoneNumber: ['',
      [
        Validators.required,
        Validators.pattern(/^[6-9][0-9]{9}$/)
      ],
    ],
    source: [null, Validators.required],
    status: [null],
    estimatedValue: [null],
    requirements: [''],
  });

allowOnlyDigits(event: KeyboardEvent) {
  const charCode = event.which ? event.which : event.keyCode;
  const input = event.target as HTMLInputElement;
  const currentValue = input.value;

  // Allow backspace, delete, arrows
  if (
    charCode === 8 ||   // backspace
    charCode === 46 ||  // delete
    charCode === 37 ||  // left arrow
    charCode === 39     // right arrow
  ) {
    return;
  }

  // Allow only digits
  if (charCode < 48 || charCode > 57) {
    event.preventDefault();
    return;
  }

  const enteredChar = String.fromCharCode(charCode);

  // ✅ First digit must be 6,7,8,9
  if (currentValue.length === 0 && !['6', '7', '8', '9'].includes(enteredChar)) {
    event.preventDefault();
    return;
  }

  // ✅ Max length 10 (extra safety)
  if (currentValue.length >= 10) {
    event.preventDefault();
  }
}


ngOnChanges(changes: SimpleChanges): void {
  if (changes['leadData'] && this.leadData && this.isEdit) {
    this.patchLeadForm(this.leadData);
  }

  // 👇 CREATE MODE SAFETY
  if (!this.isEdit) {
    this.leadForm.patchValue({ status: null });
  }
}

patchLeadForm(data: any) {
  this.leadForm.patchValue({
    id: data.id,
    contactName: data.contactName,
    companyName: data.companyName,
    email: data.email,
    phoneNumber: data.phoneNumber,
    source: data.source,
    status: data.status,                 // enum number
    requirements: data.requirements,
    estimatedValue: data.estimatedValue,
  });
}

submit() {
  if (this.leadForm.invalid) {
    this.leadForm.markAllAsTouched();
    return;
  }

  this.loading = true;
  const val = this.leadForm.value;

  const payload = {
    id: this.isEdit ? val.id : null,

    contactName: val.contactName,
    companyName: val.companyName,
    email: val.email,
    phoneNumber: val.phoneNumber,
    source: val.source,

    // 👇 KEY DIFFERENCE LIKE MEETING PAGE
    status: this.isEdit ? val.status : null,

    requirements: val.requirements,
    estimatedValue: val.estimatedValue
  };
  debugger

  const request$ = this.isEdit
    ? this.leadService.update(payload)
    : this.leadService.create(payload);

  request$.subscribe({
    next: () => {
      this.toast.add({
        severity: 'success',
        summary: 'Success',
        detail: `Lead ${this.isEdit ? 'updated' : 'created'} successfully`,
      });
      this.saved.emit();
      this.close();
    },
    error: () => {
      this.toast.add({
        severity: 'error',
        summary: 'Error',
        detail: 'Failed to save lead',
      });
      this.loading = false;
    }
  });
}


  close() {
    this.leadForm.reset();
    this.closed.emit();
  }

  isInvalid(controlName: string): boolean {
    const control = this.leadForm.get(controlName);
    return !!(control && control.invalid && (control.touched || control.dirty));
  }
}
