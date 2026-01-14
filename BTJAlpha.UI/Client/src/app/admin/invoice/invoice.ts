import { ChangeDetectorRef, Component, EventEmitter, inject, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { MessageService } from 'primeng/api';
import { InvoiceService } from '../../core/services/invoice.service';
import { PagingRequestModel } from '../../core/models/PagingRequestModel.models';
import { ClientService } from '../../core/services/client.service';

@Component({
  selector: 'app-invoice',
  imports: [ReactiveFormsModule, CommonModule, ButtonModule],
  templateUrl: './invoice.html',
  styleUrl: './invoice.scss',
})
export class Invoice {
//  invoiceForm!: FormGroup;
clientService=inject(ClientService);
  pagingRequest: PagingRequestModel = {
    pageNumber: 1,
    pageSize: 10,
  };
  clientss:any[]=[];
  client:any;
 private  cdr = inject(ChangeDetectorRef);
today:any;

  private fb = inject(FormBuilder);
  private colorService = inject(InvoiceService);
  private toast = inject(MessageService);

  @Input() invoice: any | null = null;
  @Input() isEdit = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();
  loading = false;


  invoiceForm = this.fb.group({
    // id: [0],
    name: ['', [Validators.required]],
    service: ['', [Validators.required]],
    date: ['1/1/2026', Validators.required],
    invoiceItems: this.fb.array([this.createItem()])
  });
  ngOnInit(): void {
    // this.createItem();
    this.today = new Date();
    const dueDate = new Date();
    dueDate.setDate(this.today.getDate() + 15);

    const lastInvoiceNo = Number(localStorage.getItem('invoiceNo')) || 12344;
    const newInvoiceNo = lastInvoiceNo + 1;
    localStorage.setItem('invoiceNo', newInvoiceNo.toString());

    // this.invoiceForm = this.fb.group({
    //   invoiceNo: [{ value: newInvoiceNo, disabled: true }],
    //   invoiceDate: [this.formatDate(today), Validators.required],
    //   items: this.fb.array([this.createItem()])
    // });
  }

  get invoiceItems(): FormArray {
    return this.invoiceForm.get('invoiceItems') as FormArray;
  }

  clients = [
  { id: 1, companyName: 'ABC Company' },
  { id: 2, companyName: 'XYZ Seller' },
  { id: 3, companyName: 'Global Tech' }
];


  createItem(): FormGroup {
    return this.fb.group({
      // name: ['', Validators.required],
      service: ['', Validators.required],
      detail: ['', Validators.required],
      // clientName: ['', Validators.required],
      // qty: [1, Validators.required],
      cost: [0, Validators.required],
      // subtotal: [{ value: 0, disabled: true }],
      //  isActive: [false],
    });
  }

  addItem() {
    this.invoiceItems.push(this.createItem());
  }

  removeItem(index: number) {
    this.invoiceItems.removeAt(index);
  }

  calculateSubtotal(index: number) {
    const item = this.invoiceItems.at(index);
    const qty = item.get('qty')?.value;
    const rate = item.get('rate')?.value;
    item.get('subtotal')?.setValue(qty * rate);
  }

  formatDate(): string {
    return this.today.toISOString().split('T')[0];
  }

  // submit() {
  //   console.log(this.invoiceForm.getRawValue());
  // }

  get f() {
    return this.invoiceForm.controls;
  }

  submit() {
    debugger
    if (this.invoiceForm.invalid) {
      this.invoiceForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    
    // Ensure hex code has # prefix before sending to API
    let payload = { ...this.invoiceForm.value } as any;
    // if (payload.hexCode && !payload.hexCode.startsWith('#')) {
    //   payload.hexCode = '#' + payload.hexCode;
    // }

    const request$ = this.isEdit
      ? this.colorService.update(payload)
      : this.colorService.create(payload);

    request$.subscribe({
      next: () => {
        this.toast.add({
          severity: 'success',
          summary: 'Success',
          detail: `Invoice ${this.isEdit ? 'updated' : 'created'} successfully`,
        });
        debugger;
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
  };

  close() {
    this.invoiceForm.reset();
    this.closed.emit();
  }

getGrandTotal(): number {
  return this.invoiceItems.controls.reduce((total, item) => {
    const cost = Number(item.get('cost')?.value) || 0;
    return total + cost;
  }, 0);
}

/**
   * Load clients from API with pagination
   */
  loadClients(): void {
    this.loading = true;

    this.clientService.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        debugger
         if(res.succeeded){
           this.clientss = res.data.data;
        // this.totalRecords = res.totalRecords;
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


}
