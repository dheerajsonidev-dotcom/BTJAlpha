import {
  ChangeDetectorRef,
  Component,
  EventEmitter,
  inject,
  Input,
  OnChanges,
  Output,
  SimpleChanges,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { ConfirmationService, MessageService } from 'primeng/api';
import { InvoiceService } from '../../../core/services/invoice.service';
import { PagingRequestModel } from '../../../core/models/PagingRequestModel.models';
import { Router } from '@angular/router';
import { ClientService } from '../../../core/services/client.service';
import { TableModule } from 'primeng/table';
import { CardModule } from 'primeng/card';

@Component({
  selector: 'app-invoice',
  imports: [ReactiveFormsModule, CommonModule, ButtonModule],
   providers: [
    ConfirmationService, // ✅ FIX
    MessageService, // ✅ FIX
  ],
  templateUrl: './invoice.html',
  styleUrl: './invoice.scss',
})
export class Invoice {
  // invoiceForm!: FormGroup;
    clientSerivce = inject(ClientService);
    private cdr = inject(ChangeDetectorRef);
    private confirm = inject(ConfirmationService);
    private toast = inject(MessageService);
    private router = inject(Router);
    clients1: any;
  
    // Pagination
    pageIndex = 0;
    pageSize = 10;
    totalRecords = 0;
    // Pagination + filter state
    pagingRequest: PagingRequestModel = {
      pageNumber: 1,
      pageSize: 10,
    };

  private fb = inject(FormBuilder);
  private invoiceService = inject(InvoiceService);
  // private toast = inject(MessageService);

  @Input() invoice: any | null = null;
  @Input() isEdit = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();
  loading = false;
// lastInvoiceNo:any;

  invoiceForm = this.fb.group({
    // id: [0],
    name: ['',Validators.required],
    service: ['',Validators.required],
      date: ['00/00/0000', Validators.required],
      items: this.fb.array([this.createItem()]),
  });
// today:any;
// date:any;
  ngOnInit(): void {
    // this.createItem();
    //  this.today = new Date();
    //  this.date = new Date();
    // dueDate.setDate(today.getDate() + 15);

    // this.lastInvoiceNo = Number(localStorage.getItem('invoiceNo')) || 12344;
    // this.newInvoiceNo = this.lastInvoiceNo + 1;
    // localStorage.setItem('invoiceNo', newInvoiceNo.toString());

    // this.invoiceForm = this.fb.group({
    //   invoiceNo: [{ value: newInvoiceNo, disabled: true }],
    //   invoiceDate: [this.formatDate(today), Validators.required],
    //   // dueDate: [this.formatDate(dueDate), Validators.required],
    //   items: this.fb.array([this.createItem()]),
    // });
    this.loadClients();
  }

  get items(): FormArray {
    return this.invoiceForm.get('items') as FormArray;
  }

  clients = [
    { id: 1, companyName: 'ABC Company' },
    { id: 2, companyName: 'XYZ Seller' },
    { id: 3, companyName: 'Global Tech' },
  ];

  createItem(): FormGroup {
    return this.fb.group({
      service: ['', Validators.required],
      detail: ['', Validators.required],
      // clientName: ['', Validators.required],
      // qty: [1, Validators.required],
      cost: ['', Validators.required],
      // subtotal: [{ value: 0, disabled: true }],
      // isActive: [false],
    });
  }

  addItem() {
    this.items.push(this.createItem());
  }

  removeItem(index: number) {
    this.items.removeAt(index);
  }

  // calculateSubtotal(index: number) {
  //   const item = this.items.at(index);
  //   const qty = item.get('qty')?.value;
  //   const rate = item.get('rate')?.value;
  //   item.get('subtotal')?.setValue(qty * rate);
  // }

  // formatDate(): string {
  //   return this.date.toISOString().split('T')[0];
  // }
  //  invoiceNumber(): string {
  //   return this.lastInvoiceNo;
  // }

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
      ? this.invoiceService.update(payload)
      : this.invoiceService.create(payload);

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
    this.invoiceForm.reset();
    this.closed.emit();
  }

   /**
   * Load clients from API with pagination
   */
  loadClients(): void {
    this.loading = true;

    this.clientSerivce.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        debugger;
        if (res.succeeded) {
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


}
