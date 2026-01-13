import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DrawerModule } from 'primeng/drawer';
import { TableModule } from 'primeng/table';
import { Invoice } from '../invoice/invoice';
import { DialogModule } from 'primeng/dialog';
import { ConfirmationService, MessageService } from 'primeng/api';
import { AddClient } from '../add-client/add-client';
import { InvoiceService } from '../../core/services/invoice.service';
import { PagingRequestModel } from '../../core/models/PagingRequestModel.models';
import { ClientService } from '../../core/services/client.service';
// import { ProgressSpinnerModule } from 'primeng/progressspinner';

@Component({
  selector: 'app-client-list',
  imports: [CommonModule,
    TableModule,
    ButtonModule,
    CardModule,RouterLink, RouterLinkActive,
  DrawerModule, Invoice,DialogModule, AddClient],
   providers: [
    ConfirmationService,   // ✅ FIX
    MessageService      // ✅ FIX
  ],
  templateUrl: './client-list.html',
  styleUrl: './client-list.scss',
})
export class ClientList {
 // Drawer state
  visible = false;
  isEdit = false;
  selectedInvoice!: any;

    loading=false;
  clientSerivce=inject(ClientService);
 private  cdr = inject(ChangeDetectorRef);
 private confirm=inject(ConfirmationService) ;
    private toast=inject(MessageService) ;
    private router = inject(Router);
  clients1:any;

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
      companyName: 'ABC Company',
      address: 'Street 12, New York, USA',
      email: 'client@abc.com'
    },
    {
      id: 2,
      companyName: 'XYZ Seller',
      address: 'Market Road, London, UK',
      email: 'xyz@seller.com'
    }
  ];

  sendInvoice(client: any) {
    console.log('Send invoice to:', client);
    alert(`Invoice page for ${client.companyName}`);
  }


   /**
   * Open drawer for new client
   */
  openNew(): void {
    debugger;
    this.isEdit = false;
    this.selectedInvoice = {
      id: 0,
      uid:"",
      name: '',
      hexCode: '#000000',
      isActive: true,
    };
    this.visible = true;
  }

  /**
   * Open drawer for edit
   */
  editClient(invoice: any): void {
    this.isEdit = true;
    this.selectedInvoice = { ...invoice };
    this.visible = true;
  }

    /**
   * After save callback
   */
  // onSaved(): void {
  //   this.visible = false;
  //   this.loadClients();

  // }

  ngOnInit(){
    this.loadClients();
  }
 /**
   * Load clients from API with pagination
   */
  loadClients(): void {
    this.loading = true;

    this.clientSerivce.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        debugger
         if(res.succeeded){
           this.clients1 = res.data.data;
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
   * Delete client
   */
  deleteClient(client: any): void {
    debugger;
    this.confirm.confirm({
      header: 'Confirm Delete',
      message: `Are you sure you want to delete "${client.name}"?`,
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Delete',
      rejectLabel: 'Cancel',
      acceptButtonStyleClass: 'p-button-danger',
      accept: () => {
        this.clientSerivce.delete(client.id).subscribe({
          next: () => {
            debugger;
            this.toast.add({
              severity: 'success',
              summary: 'Deleted',
              detail: 'Client deleted successfully',
            });
            this.loadClients();
          },
          error: () => {
            this.toast.add({
              severity: 'error',
              summary: 'Error',
              detail: 'Failed to delete client',
            });
          },
        });
      },
    });
  }

  viewProject(id:any){
    debugger;
     this.router.navigate(
    ['/admin/client-project'],
    {
      state: { clientId: id }
    }
  );
  }

}
