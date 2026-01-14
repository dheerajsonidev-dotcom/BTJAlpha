import {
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
import { MessageService } from 'primeng/api';
import { InvoiceService } from '../../../core/services/invoice.service';

@Component({
  selector: 'app-invoice',
  imports: [ReactiveFormsModule, CommonModule, ButtonModule],
  templateUrl: './invoice.html',
  styleUrl: './invoice.scss',
})
export class Invoice {
  invoiceForm!: FormGroup;

  private fb = inject(FormBuilder);
  private colorService = inject(InvoiceService);
  private toast = inject(MessageService);

  @Input() invoice: any | null = null;
  @Input() isEdit = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();
  loading = false;

  invoiceForm1 = this.fb.group({
    id: [0],
    name: ['', [Validators.required, Validators.minLength(2)]],
    // Default to black so color picker has a value
    hexCode: ['#000000', [Validators.required]],
    isActive: [true],
  });

  ngOnInit(): void {
    // this.createItem();
    const today = new Date();
    const dueDate = new Date();
    dueDate.setDate(today.getDate() + 15);

    const lastInvoiceNo = Number(localStorage.getItem('invoiceNo')) || 12344;
    const newInvoiceNo = lastInvoiceNo + 1;
    localStorage.setItem('invoiceNo', newInvoiceNo.toString());

    this.invoiceForm = this.fb.group({
      invoiceNo: [{ value: newInvoiceNo, disabled: true }],
      invoiceDate: [this.formatDate(today), Validators.required],
      // dueDate: [this.formatDate(dueDate), Validators.required],
      items: this.fb.array([this.createItem()]),
    });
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
      name: ['', Validators.required],
      detail: ['', Validators.required],
      clientName: ['', Validators.required],
      qty: [1, Validators.required],
      rate: [0, Validators.required],
      subtotal: [{ value: 0, disabled: true }],
      isActive: [false],
    });
  }

  addItem() {
    this.items.push(this.createItem());
  }

  removeItem(index: number) {
    this.items.removeAt(index);
  }

  calculateSubtotal(index: number) {
    const item = this.items.at(index);
    const qty = item.get('qty')?.value;
    const rate = item.get('rate')?.value;
    item.get('subtotal')?.setValue(qty * rate);
  }

  formatDate(date: Date): string {
    return date.toISOString().split('T')[0];
  }

  submit() {
    console.log(this.invoiceForm.getRawValue());
  }

  get f() {
    return this.invoiceForm.controls;
  }

  // submit() {
  //   debugger
  //   if (this.invoiceForm.invalid) {
  //     this.invoiceForm.markAllAsTouched();
  //     return;
  //   }

  //   this.loading = true;

  //   // Ensure hex code has # prefix before sending to API
  //   let payload = { ...this.invoiceForm.value } as any;
  //   // if (payload.hexCode && !payload.hexCode.startsWith('#')) {
  //   //   payload.hexCode = '#' + payload.hexCode;
  //   // }

  //   const request$ = this.isEdit
  //     ? this.colorService.update(payload)
  //     : this.colorService.create(payload);

  //   request$.subscribe({
  //     next: () => {
  //       this.toast.add({
  //         severity: 'success',
  //         summary: 'Success',
  //         detail: `Invoice ${this.isEdit ? 'updated' : 'created'} successfully`,
  //       });
  //       this.saved.emit();
  //       this.close(); // Close drawer handled by parent via event
  //     },
  //     error: (err) => {
  //       console.error(err);
  //       this.toast.add({
  //         severity: 'error',
  //         summary: 'Error',
  //         detail: 'Failed to save invoice',
  //       });
  //       this.loading = false;
  //     },
  //   });
  // }

  close() {
    this.invoiceForm.reset();
    this.closed.emit();
  }
}
