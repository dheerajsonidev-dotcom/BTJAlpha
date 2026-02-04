import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RegistrationService } from '../../../core/services/registration.service';
import { Router } from '@angular/router';
import { ConfirmationService, MessageService } from 'primeng/api';
import { DialogModule } from 'primeng/dialog';
import { DrawerModule } from 'primeng/drawer';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { AddRegistration } from './add-registration/add-registration';

@Component({
  selector: 'app-registration-list',
  imports: [CommonModule,ReactiveFormsModule ,TableModule,
    ButtonModule,
    CardModule,
    DrawerModule,
    DialogModule,AddRegistration],
  providers: [
    ConfirmationService, // ✅ FIX
    MessageService, // ✅ FIX
  ],
  templateUrl: './registration-list.html',
  styleUrl: './registration-list.scss',
})
export class RegistrationList {
 private studentService = inject(RegistrationService);

  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);
  private confirm = inject(ConfirmationService);
  private toast = inject(MessageService);
  students: any[] = [];
  loading = false;

  visible = false;
  isEdit = false;
  selectedStudent: any = null;

  ngOnInit() {
    this.loadStudents();
  }

  loadStudents() {
    this.loading = true;

    this.studentService.getAll({
      pageNumber: 1,
      pageSize: 50
    }).subscribe({
      next: res => {
        if (res.succeeded) {
          this.students = res.data.data;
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

  openNew() {
    this.isEdit = false;
    this.selectedStudent = null;
    this.visible = true;
  }

  viewStudent(student: any) {
  this.router.navigate(
    ['/admin/registration-view', student.id],
    { state: { student } }
  );
}

  editStudent(student: any) {
    this.isEdit = true;
    this.selectedStudent = { ...student };
    this.visible = true;
  }

    getRemainingFee(student: any): number {
    const total = Number(student.totalFee) || 0;
    const paid = Number(student.paidFee) || 0;
    return total - paid;
  }
}
