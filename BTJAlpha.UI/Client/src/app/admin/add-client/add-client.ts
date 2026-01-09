import { CommonModule, NgIf} from '@angular/common';
import { Component, inject, Input, Output, EventEmitter } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { InvoiceService } from '../../core/services/invoice.service';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'app-add-client',
  imports: [CommonModule,ReactiveFormsModule,ButtonModule],
  templateUrl: './add-client.html',
  styleUrl: './add-client.scss',
})
export class AddClient {
//  clientForm: FormGroup;

   private fb = inject(FormBuilder);
  private colorService = inject(InvoiceService);
  private toast = inject(MessageService);

  @Input() invoice: any | null = null;
  @Input() isEdit = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();
  loading = false;

    clientForm = this.fb.group({
      companyName: ['', Validators.required],
      address: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]]
    });
  

  saveClient() {
    if (this.clientForm.invalid) {
      this.clientForm.markAllAsTouched();
      return;
    }

    console.log('Client Details:', this.clientForm.value);
    alert('Client details saved successfully!');
  }

  get f() {
    return this.clientForm.controls;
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
    this.clientForm.reset();
    this.closed.emit();
  }

}
