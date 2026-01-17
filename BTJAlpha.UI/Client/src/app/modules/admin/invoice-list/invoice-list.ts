import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DrawerModule } from 'primeng/drawer';
import { TableModule } from 'primeng/table';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Invoice } from './invoice/invoice';
import { DialogModule } from 'primeng/dialog';
import { InvoiceService } from '../../../core/services/invoice.service';
import { PagingRequestModel } from '../../../core/models/PagingRequestModel.models';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import "primeicons/primeicons.css";
// import * as bootstrap from 'bootstrap';

// import { Component } from '@angular/core';

declare var bootstrap: any;
@Component({
  selector: 'app-invoice-list',
  imports: [
    CommonModule,
    TableModule,
    ButtonModule,
    CardModule,
    DrawerModule,
    Invoice,
    DialogModule,
     ConfirmDialogModule
  ],
  providers: [
    ConfirmationService, // ✅ FIX
    MessageService, // ✅ FIX
  ],
  templateUrl: './invoice-list.html',
  styleUrl: './invoice-list.scss',
})
export class InvoiceList {
  // Drawer state
  visible = false;
  isEdit = false;
  selectedInvoice!: any;

  loading = false;
  invoiceSerivce = inject(InvoiceService);
  private cdr = inject(ChangeDetectorRef);
  private confirm = inject(ConfirmationService);
  private toast = inject(MessageService);
  invocies: any;

  // Pagination
  pageIndex = 0;
  pageSize = 10;
  totalRecords = 0;
  // Pagination + filter state
  pagingRequest: PagingRequestModel = {
    pageNumber: 1,
    pageSize: 10,
  };

  clients = [
    {
      id: 1,
      item: 'Jagannath Temple',
      detail: 'Street 12, New York, USA',
      price: '800',
    },
    {
      id: 2,
      item: 'JEE Couching',
      detail: 'Market Road, London, UK',
      price: '900',
    },
  ];

  sendInvoice(client: any) {
    console.log('Send invoice to:', client);
    alert(`Invoice page for ${client.companyName}`);
  }

  /**
   * Open drawer for new invoice
   */
  openNew(): void {
    debugger;
    this.isEdit = false;
    // this.selectedInvoice = {
    //   id: 0,
    //   uid: '',
    //   name: '',
    //   hexCode: '#000000',
    //   isActive: true,
    // };
    this.visible = true;
  }

  /**
   * Open drawer for edit
   */
  editInvoice(invoice: any): void {
    this.isEdit = true;
    this.selectedInvoice = { ...invoice };
    this.visible = true;
  }

  ngOnInit() {
    this.loadInvoices();
  }

  /**
   * After save callback
   */
  onSaved(): void {
    this.visible = false;
    this.loadInvoices();
  }
  /**
   * Load invoices from API with pagination
   */
  loadInvoices(): void {
    this.loading = true;

    this.invoiceSerivce.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        debugger;
        if (res.succeeded) {
          this.invocies = res.data.data;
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
   * Delete invocie
   */
  // deleteColor(invoice: any): void {
  //   this.confirm.confirm({
  //     header: 'Confirm Delete',
  //     message: `Are you sure you want to delete "${invoice.name}"?`,
  //     icon: 'pi pi-exclamation-triangle',
  //     acceptLabel: 'Delete',
  //     rejectLabel: 'Cancel',
  //     acceptButtonStyleClass: 'p-button-danger',
  //     accept: () => {
  //       this.invoiceSerivce.delete(invoice.id).subscribe({
  //         next: () => {
  //           this.toast.add({
  //             severity: 'success',
  //             summary: 'Deleted',
  //             detail: 'Invoice deleted successfully',
  //           });
  //           this.loadInvoices();
  //         },
  //         error: () => {
  //           this.toast.add({
  //             severity: 'error',
  //             summary: 'Error',
  //             detail: 'Failed to delete invoice',
  //           });
  //         },
  //       });
  //     },
  //   });
  // }

  /**
   * Calculate total value of all invoices
   */
  getTotalValue(): number {
    if (!this.clients || this.clients.length === 0) {
      return 0;
    }
    return this.clients.reduce((total, invoice) => {
      const price = parseFloat(invoice.price) || 0;
      return total + price;
    }, 0);
  }

  viewInvoice(invoice: any) {
    console.log('View invoice:', invoice);
  }


generatePdf(invoice: any) {
  const addGst = confirm('Do you want to add GST to this invoice?');

  if (addGst) {
    console.log('YES - Add GST');
  } else {
    console.log('NO - Without GST');
  }

  // Call backend / PDF logic here
}




}
