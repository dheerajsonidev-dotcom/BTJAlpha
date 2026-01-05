import { CommonModule } from '@angular/common';
import { Component , OnInit} from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-invoice',
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './invoice.html',
  styleUrl: './invoice.scss',
})
export class Invoice {
 invoiceForm!: FormGroup;

  constructor(private fb: FormBuilder) {}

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
      items: this.fb.array([this.createItem()])
    });
  }

  get items(): FormArray {
    return this.invoiceForm.get('items') as FormArray;
  }

  clients = [
  { id: 1, companyName: 'ABC Company' },
  { id: 2, companyName: 'XYZ Seller' },
  { id: 3, companyName: 'Global Tech' }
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
}
