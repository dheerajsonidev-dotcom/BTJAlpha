import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  Output,
  inject,
  ChangeDetectorRef,
  SimpleChanges
} from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { SalarySlipService } from '../../../../core/services/salarySlip.service';

@Component({
  selector: 'app-add-slip',
  imports: [CommonModule,ReactiveFormsModule],
   providers: [MessageService],
  templateUrl: './add-slip.html',
  styleUrl: './add-slip.scss',
})
export class AddSlip {
private fb = inject(FormBuilder);
  private salaryService = inject(SalarySlipService);
  private toast = inject(MessageService);
  private cdr = inject(ChangeDetectorRef);

  @Input() salarySlip: any | null = null;
  @Input() isEdit = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();

  loading = false;

  salaryForm: FormGroup = this.fb.group({
    id: [null],
    employeeId: ['', Validators.required],
    employeeName: ['', Validators.required],
    department: ['', Validators.required],
    month: ['', Validators.required],
    basicSalary: [null, Validators.required],
    hra: [0],
    epf: [0],
    tds: [0],
    netSalary: [null, Validators.required],
  });

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['salarySlip'] && this.salarySlip && this.isEdit) {
      this.patchSalaryForm(this.salarySlip);
    }
  }

  patchSalaryForm(data: any) {
    this.salaryForm.patchValue({
      id: data.id,
      employeeId: data.employeeId,
      employeeName: data.employeeName,
      department: data.department,
      month: data.month,
      basicSalary: data.basicSalary,
      hra: data.hra,
      epf: data.epf,
      tds: data.tds,
      netSalary: data.netSalary,
    });
  }

  submit() {
    if (this.salaryForm.invalid) {
      this.salaryForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    const val = this.salaryForm.value;

    const payload = {
      id: this.isEdit ? val.id : null,
      employeeId: val.employeeId,
      employeeName: val.employeeName,
      department: val.department,
      month: val.month,
      basicSalary: val.basicSalary,
      hra: val.hra,
      epf: val.epf,
      tds: val.tds,
      netSalary: val.netSalary,
    };

    const request$ = this.isEdit
      ? this.salaryService.update(payload)
      : this.salaryService.create(payload);

    request$.subscribe({
      next: () => {
        this.toast.add({
          severity: 'success',
          summary: 'Success',
          detail: `Salary slip ${this.isEdit ? 'updated' : 'created'} successfully`,
        });
        this.saved.emit();
        this.close();
      },
      error: () => {
        this.toast.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to save salary slip',
        });
        this.loading = false;
      }
    });
  }

  close() {
    this.salaryForm.reset();
    this.closed.emit();
  }

  isInvalid(controlName: string): boolean {
    const control = this.salaryForm.get(controlName);
    return !!(control && control.invalid && (control.touched || control.dirty));
  }
}
