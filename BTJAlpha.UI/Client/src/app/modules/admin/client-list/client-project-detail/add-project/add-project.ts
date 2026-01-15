import { CommonModule } from '@angular/common';
import { Component, Input, Output, EventEmitter, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { ProjectService } from '../../../../../core/services/project.service';
import { Project } from '../../../../../core/models/admin.model';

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

  @Input() invoice: any | null = null;
  @Input() isEdit = false;
  loading = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();
  projectForm: FormGroup;
  constructor(private fb: FormBuilder) {
    this.projectForm = this.fb.group({
      id: [null],
      name: ['', Validators.required],
      billingType: ['', Validators.required],
      totalContractValue: ['', Validators.required],
      startDate: ['', Validators.required],
      estimatedCompletionDate: ['', Validators.required],
      description: [''],
    });
  }

  // submit() {
  //   if (this.projectForm.invalid) {
  //     this.projectForm.markAllAsTouched();
  //     return;
  //   }

  // console.log('Project payload:', this.projectForm.value);

  reset() {
    this.projectForm.reset();
  }

  saveClient() {
    if (this.projectForm.invalid) {
      this.projectForm.markAllAsTouched();
      return;
    }

    console.log('Client Details:', this.projectForm.value);
    alert('Client details saved successfully!');
  }

  get f() {
    return this.projectForm.controls;
  }

  submit() {
    debugger;
    if (this.projectForm.invalid) {
      this.projectForm.markAllAsTouched();
      return;
    }

    this.loading = true;

    // Ensure hex code has # prefix before sending to API
    let payload = { ...this.projectForm.value } as Project;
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
