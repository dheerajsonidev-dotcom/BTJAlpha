import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { SalarySlipService } from '../../../core/services/salarySlip.service';
import { PagingRequestModel } from '../../../core/models/PagingRequestModel.models';
import { ConfirmationService, MessageService } from 'primeng/api';
import { CommonModule } from '@angular/common';
import { AddLeads } from '../leads-list/add-leads/add-leads';
import { FormsModule } from '@angular/forms';
import { AddSlip } from './add-slip/add-slip';

@Component({
  selector: 'app-salary-slip-list',
   imports: [CommonModule,AddSlip,FormsModule],
   providers: [
    ConfirmationService, // ✅ FIX
    MessageService, // ✅ FIX
  ],
  templateUrl: './salary-slip-list.html',
  styleUrl: './salary-slip-list.scss',
})
export class SalarySlipList {
salarySlips: any[] = [];
  loading = false;

  visible = false;
  isEdit = false;
  selectedSlip: any;

  constructor(
    private router: Router,
    private salaryService: SalarySlipService,
    private cdr: ChangeDetectorRef
  ) {}
  private toast = inject(MessageService);
     // Pagination
    pageIndex = 0;
    pageSize = 10;
    totalRecords = 0;
    // Pagination + filter state
    pagingRequest: PagingRequestModel = {
      pageNumber: 1,
      pageSize: 10,
    };

  ngOnInit() {
    this.loadSlips();
  }

  // loadSlips() {
  //   this.loading = true;
  //   this.salaryService.getAll().subscribe(res => {
  //     this.salarySlips = res.data;
  //     this.loading = false;
  //     this.cdr.detectChanges();
  //   });
  // }
 loadSlips() {
    this.loading = true;
   debugger
    this.salaryService.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        if (res.succeeded) {
          this.salarySlips = res.data.data;
          this.totalRecords = res.totalRecords;
        }
        this.loading = false;
        this.cdr.detectChanges();
        debugger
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

  openNew() {
    this.isEdit = false;
    this.selectedSlip = null;
    this.visible = true;
  }

  editSlip(slip: any) {
    this.isEdit = true;
    this.selectedSlip = slip;
    this.visible = true;
  }

  viewSlip(slip: any) {
    this.router.navigate(['/admin/view-salary-slip', slip.id], {
      state: { slip }
    });
  }

  onSaved() {
    this.visible = false;
    this.loadSlips();
  }
}
