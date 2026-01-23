import { ChangeDetectorRef, Component, inject, NgModule } from '@angular/core';
import { PagingRequestModel } from '../../../core/models/PagingRequestModel.models';
import { LeadsService } from '../../../core/services/leads.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ConfirmationService, MessageService } from 'primeng/api';
import { AddLeads } from './add-leads/add-leads';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-leads-list',
  imports: [CommonModule,AddLeads,FormsModule],
   providers: [
    ConfirmationService, // ✅ FIX
    MessageService, // ✅ FIX
  ],
  templateUrl: './leads-list.html',
  styleUrl: './leads-list.scss',
})
export class LeadsList {
selectedStatus: number | null = null;
searchText: string = '';

  // Drawer state
  visible = false;
  isEdit = false;
  selectedLead!: any;

  leads: any[] = [];
  loading = false;
  private cdr = inject(ChangeDetectorRef)
  private toast = inject(MessageService);
  private confirm = inject(ConfirmationService);

   // Pagination
  pageIndex = 0;
  pageSize = 10;
  totalRecords = 0;
  // Pagination + filter state
  pagingRequest: PagingRequestModel = {
    pageNumber: 1,
    pageSize: 10,
  };

  router=inject(Router)
  leadsService=inject(LeadsService)

  ngOnInit() {
    this.loadLeads();
  }

  loadLeads() {
    this.loading = true;
debugger
    this.leadsService.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        if (res.succeeded) {
          this.leads = res.data.data;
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

  mapStatus(status: number): string {
    switch (status) {
      case 0: return 'New';
      case 1: return 'Contacted';
      case 2: return 'Qualified';
      case 3: return 'Lost';
      default: return '-';
    }
  }

  viewLead(lead: any): void {
    this.router.navigate(['/admin/view-leads', lead.id], {
      state: { lead }
    });
  };

    /**
   * Open drawer for new invoice
   */
  openNew(): void {
    // debugger;
    this.isEdit = false;
    this.visible = true;
  }
  /**
   * Open drawer for edit
   */
  editLead(lead: any): void {
    this.isEdit = true;
    this.selectedLead = { ...lead };
    this.visible = true;
  }
  /**
   * After save callback
   */
  onSaved(): void {
    this.visible = false;
    this.loadLeads();
  }

  applyFilters(): void {
  this.pagingRequest.pageNumber = 1;

  this.pagingRequest.search = this.searchText?.trim() || null;
  this.pagingRequest.status = this.selectedStatus;

  this.loadLeads();
}

clearFilters() {
  this.searchText = '';
  this.selectedStatus = null;

  this.loadLeads(); // reload all leads
}

}
