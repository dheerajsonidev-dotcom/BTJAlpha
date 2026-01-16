import { CommonModule } from '@angular/common';
import { Component, Input, Output, EventEmitter, inject, SimpleChanges } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { ProjectService } from '../../../../../core/services/project.service';
import { Project } from '../../../../../core/models/client.model';

export function futureDateValidator(
  control: AbstractControl
): ValidationErrors | null {
  if (!control.value) {
    return null; // let required validator handle empty
  }

  const selectedDate = new Date(control.value);
  const today = new Date();

  // Remove time part for accurate comparison
  today.setHours(0, 0, 0, 0);

  return selectedDate > today ? null : { notFutureDate: true };
};

@Component({
  selector: 'app-add-project',
  imports: [CommonModule, ReactiveFormsModule, ButtonModule],
  templateUrl: './add-project.html',
  styleUrl: './add-project.scss',
})
export class AddProject {
  // private fb = inject(FormBuilder);
  private projectService = inject(ProjectService);
  private toast = inject(MessageService);

  @Input() projectData: any | null = null;
  @Input() clientId: any | null = null;
  @Input() isEdit = false;
  loading = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();
  projectForm: FormGroup;
  constructor(private fb: FormBuilder) {
    this.projectForm = this.fb.group({
      id: [null],
      clientId: [null],
      name: ['', Validators.required],
      billingType: ['', Validators.required],
      totalContractValue: ['', Validators.required],
      startDate: ['', Validators.required],
      estimatedCompletionDate: ['',
        [Validators.required, futureDateValidator], // ✅ FIX
     ],
      description: [''],
    });
  }



  reset() {
    this.projectForm.reset();
  }

  get f() {
    return this.projectForm.controls;
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['projectData'] && this.projectData && this.isEdit) {
      this.patchForm(this.projectData);
    }
  }

  patchForm(data: any) {
    debugger
    this.projectForm.patchValue({
      id: data.id,
      clientId: this.clientId,
      name: data.name,
      billingType: this.mapBillingType(data.billingType),
      totalContractValue: data.totalContractValue,
      startDate: this.toDateInput(data.startDate),
      estimatedCompletionDate: this.toDateInput(data.estimatedCompletionDate),
      description: data.description,
    });
  };

  mapBillingType(value: string): number | null {
  switch (value) {
    case 'Fixed': return 0;
    case 'TermBased': return 1;
    case 'Hourly': return 2;
    default: return null;
  }
};

toDateInput(value: string | null): string | null {
  if (!value) return null;
  return value.split('T')[0]; // "2026-01-30"
};



  submit() {
    debugger;
    if (this.projectForm.invalid) {
      this.projectForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    const val = this.projectForm.value;
    
   // Mapping UI to C# Request Model (Wrapping address in a List)
    const payload: Project = {
      id: this.isEdit ? val.id : null,
      clientId: this.clientId ,
      name: val.name,
      billingType: val.billingType ?? null,
      totalContractValue: val.totalContractValue ?? null,
      startDate: val.startDate ?? null,
      estimatedCompletionDate: val.estimatedCompletionDate ?? null,
      description: val.description ?? null,
    };

    debugger
    // let payload = { ...this.projectForm.value } as Project;
    // if (payload.hexCode && !payload.hexCode.startsWith('#')) {
    //   payload.hexCode = '#' + payload.hexCode;
    // }

    const request$ = this.isEdit
      ? this.projectService.update(payload)
      : this.projectService.create(payload);
    debugger;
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
    this.projectForm.reset();
    this.closed.emit();
  }
}
