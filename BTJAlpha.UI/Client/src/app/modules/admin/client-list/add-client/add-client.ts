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
import { HttpClient } from '@angular/common/http';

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

  @Input() clientData: any | null = null; 
  @Input() isEdit = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();
  constructor(private http: HttpClient) {}

  loading = false;

  ngOnInit() {
// this.clientForm.get('pincode')?.valueChanges.subscribe((pincode: string | null) => {
//   if (pincode && pincode.length === 6) {
//     this.fetchCityState(pincode);
//   } else {
//     this.clearCityState();
//   }
// });
}

// made a proxy.conf.json file for this api to run
fetchCityState(pincode: string) {
  // debugger
  this.http.get<any>(`/pincode/${pincode}`)
    .subscribe({
      next: (res) => {
        if (res[0].Status === 'Success') {
          const postOffice = res[0].PostOffice[0];

          this.clientForm.patchValue({
            city: postOffice.District,
            state: postOffice.State,
            country: 'India'
          });
          // debugger

          // clear pincode error if valid
          this.clientForm.get('pincode')?.setErrors(null);
        } else {
          this.setInvalidPincode();
        }
      },
      error: () => {
        this.setInvalidPincode();
      }
    });
}

setInvalidPincode() {
  this.clearCityState();
  this.clientForm.get('pincode')?.setErrors({ invalidPincode: true });
}

clearCityState() {
  this.clientForm.patchValue({
    city: '',
    state: ''
  });
}

  clientForm = this.fb.group({
    id: [null],
    company: ['', Validators.required],
    name: ['', Validators.required],
    phoneNumber: ['', [Validators.required, Validators.pattern('^[6-9][0-9]*$'),Validators.maxLength(10),Validators.minLength(10)]],
    email: ['', [Validators.required, Validators.email]],
    // Single address object for UI simplicity, will be mapped to List for API
    street: ['', Validators.required],
    area: [''],
    city: ['', Validators.required],
    state: ['', Validators.required],
    country: ['India', Validators.required],
    pincode: ['', [Validators.required, Validators.pattern('^[0-9]{5,6}$')]],
  });

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['clientData'] && this.clientData && this.isEdit) {
      this.patchForm(this.clientData);
    }
  }

  patchForm(data: any) {
    // debugger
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

      // debugger;
    request$.subscribe({
      next: () => {
        this.toast.add({
          severity: 'success',
          summary: 'Success',
          detail: `Client ${this.isEdit ? 'updated' : 'created'} successfully`,
        });
        this.saved.emit();
          setTimeout(() => {
            this.close();
          });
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
