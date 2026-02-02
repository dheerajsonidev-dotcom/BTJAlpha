import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { PagingRequestModel } from '../../../core/models/PagingRequestModel.models';
import { ConfirmationService, MessageService } from 'primeng/api';
import { KycService } from '../../../core/services/kyc.service';
import { CardModule } from 'primeng/card';
import { DrawerModule } from 'primeng/drawer';
import { DialogModule } from 'primeng/dialog';
import { AddClient } from '../client-list/add-client/add-client';
import { AddKyc } from './add-kyc/add-kyc';

@Component({
  selector: 'app-kyc',
  imports: [    CommonModule,
    TableModule,
    ButtonModule,
    CardModule,
    DrawerModule,
    DialogModule,
    AddKyc],
  providers: [
    ConfirmationService, // ✅ FIX
    MessageService, // ✅ FIX
  ],
  templateUrl: './kyc.html',
  styleUrl: './kyc.scss',
})
export class Kyc {
    // Drawer state
  visible = false;
  isEdit = false;
  selectedKyc!: any;

  private kycService = inject(KycService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);
  private confirm = inject(ConfirmationService);
  private toast = inject(MessageService);

  loading = false;
  kycs: any[] = [];

    // Pagination
  pageIndex = 0;
  pageSize = 10;
  totalRecords = 0;
  pagingRequest: PagingRequestModel = {
    pageNumber: 1,
    pageSize: 10,
  };

  ngOnInit() {
    this.loadKycs();
  }

  loadKycs() {
    this.loading = true;
    this.kycService.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        if (res.succeeded) {
          debugger
          this.kycs = res.data.data;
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

  openNew() {
        // debugger;
    this.isEdit = false;
    
    this.visible = true;
  }

  editKyc(kyc: any) {
    this.isEdit = true;
    this.selectedKyc = { ...kyc };
    this.visible = true;
  }

viewKyc(kyc: any) {
  this.router.navigate(
    ['/admin/kyc-view', kyc.kycId],
    { state: { kyc } }
  );
}

}
