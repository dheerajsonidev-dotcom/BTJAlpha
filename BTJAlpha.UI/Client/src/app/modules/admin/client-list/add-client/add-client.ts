import { CommonModule } from '@angular/common';
import {
  Component,
  inject,
  Input,
  Output,
  EventEmitter,
  OnChanges,
  SimpleChanges,
} from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { ClientService } from '../../../../core/services/client.service';
import { Client } from '../../../../core/models/client.model';

@Component({
  selector: 'app-add-client',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ButtonModule],
  templateUrl: './add-client.html',
  styleUrl: './add-client.scss',
})
export class AddClient implements OnChanges {
  private fb = inject(FormBuilder);
  private clientService = inject(ClientService);
  private toast = inject(MessageService);

  @Input() clientData: any | null = null; // Changed from 'invoice' to 'clientData'
  @Input() isEdit = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();

  loading = false;

  clientForm = this.fb.group({
    id: [null],
    company: ['', Validators.required],
    name: ['', Validators.required],
    phoneNumber: ['', [Validators.required, Validators.pattern('^[0-9]{10,15}$')]],
    email: ['', [Validators.required, Validators.email]],
    // Single address object for UI simplicity, will be mapped to List for API
    street: ['', Validators.required],
    area: ['', Validators.required],
    city: ['', Validators.required],
    state: ['', Validators.required],
    country: ['India', Validators.required],
    pincode: [null, [Validators.required, Validators.pattern('^[0-9]{5,6}$')]],
  });

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['clientData'] && this.clientData && this.isEdit) {
      this.patchForm(this.clientData);
    }
  }

  patchForm(data: any) {
    debugger
    const mainAddress = data.address || {};
    this.clientForm.patchValue({
      id: data.id,
      company: data.company,
      name: data.name,
      phoneNumber: data.phoneNumber,
      email: data.email,
      street: mainAddress.street,
      area: mainAddress.area,
      city: mainAddress.city,
      state: mainAddress.state,
      country: mainAddress.country,
      pincode: mainAddress.pincode,
    });
  }

  submit() {
    if (this.clientForm.invalid) {
      this.clientForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    const val = this.clientForm.value;

    // Mapping UI to C# Request Model (Wrapping address in a List)
   const payload: Client = {
  id: this.isEdit ? val.id : null,
  name: val.name,
  company: val.company ?? null,
  phoneNumber: val.phoneNumber ?? null,
  email: val.email ?? null,

  address: {
    street: val.street,
    area: val.area,
    city: val.city,
    state: val.state,
    country: val.country,
    pincode: Number(val.pincode),   // ✅ ensure number
  },
}as Client;


    const request$ = this.isEdit
      ? this.clientService.update(payload)
      : this.clientService.create(payload);

      debugger;
    request$.subscribe({
      next: () => {
        this.toast.add({
          severity: 'success',
          summary: 'Success',
          detail: `Client ${this.isEdit ? 'updated' : 'created'} successfully`,
        });
        this.saved.emit();
        this.close();
      },
      error: (err) => {
        this.loading = false;
        this.toast.add({
          severity: 'error',
          summary: 'Error',
          detail: err.error?.messages?.[0] || 'Failed to save client',
        });
      },
    });
  }

  close() {
    this.clientForm.reset({ country: 'India' });
    this.closed.emit();
  }
}
