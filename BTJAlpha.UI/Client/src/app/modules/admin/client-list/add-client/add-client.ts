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
  @Input() isKyc = false;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();
  constructor(private http: HttpClient) {}

  loading = false;

  ngOnInit() {
    if (this.isKyc) {
      this.makeOnlyKycEditable();
    }
    // this.clientForm.get('pincode')?.valueChanges.subscribe((pincode: string | null) => {
    //   if (pincode && pincode.length === 6) {
    //     this.fetchCityState(pincode);
    //   } else {
    //     this.clearCityState();
    //   }
    // });
  }

  makeOnlyKycEditable() {
    // Disable everything first
    Object.keys(this.clientForm.controls).forEach((key) => {
      this.clientForm.get(key)?.disable();
    });

    // Enable only KYC + Bank fields
    const kycFields = [
      'cinNumber',
      'panNumber',
      'gstNumber',
      'notes',
      'kycStatus',
      'bankName',
      'accountHolderName',
      'accountNumber',
      'ifscOrSwiftCode',
    ];

    kycFields.forEach((field) => {
      this.clientForm.get(field)?.enable();
    });
  }

  // made a proxy.conf.json file for this api to run
  fetchCityState(pincode: string) {
    // debugger
    this.http.get<any>(`/pincode/${pincode}`).subscribe({
      next: (res) => {
        if (res[0].Status === 'Success') {
          const postOffice = res[0].PostOffice[0];

          this.clientForm.patchValue({
            city: postOffice.District,
            state: postOffice.State,
            country: 'India',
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
      },
    });
  }

  setInvalidPincode() {
    this.clearCityState();
    this.clientForm.get('pincode')?.setErrors({ invalidPincode: true });
  }

  clearCityState() {
    this.clientForm.patchValue({
      city: '',
      state: '',
    });
  }

  clientForm = this.fb.group({
    id: [null],

    name: ['', Validators.required],
    company: ['', Validators.required],
    phoneNumber: ['', [Validators.required, Validators.pattern('^[6-9][0-9]{9}$')]],
    email: ['', [Validators.required, Validators.email]],

    // Address
    street: ['', Validators.required],
    area: [''],
    city: ['', Validators.required],
    state: ['', Validators.required],
    country: ['India', Validators.required],
    pincode: ['', [Validators.required, Validators.pattern('^[0-9]{6}$')]],

    // KYC
    cinNumber: [''],
    panNumber: [''],
    gstNumber: [''],
    notes: [''],
    kycStatus: [1],

    // Bank
    bankName: [''],
    accountHolderName: [''],
    accountNumber: [''],
    ifscOrSwiftCode: [''],
  });

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['clientData'] && this.clientData && this.isEdit) {
      this.patchForm(this.clientData);
    }
    if (changes['clientData'] && this.clientData && this.isKyc) {
      this.patchForm(this.clientData);
    }
  }

  patchForm(data: any) {
    const address = data.address || {};
    const kyc = data.kyc || {};
    const bank = kyc.bank || {};

    this.clientForm.patchValue({
      id: data.id,
      name: data.name,
      company: data.company,
      phoneNumber: data.phoneNumber,
      email: data.email,

      // Address
      street: address.street,
      area: address.area,
      city: address.city,
      state: address.state,
      country: address.country,
      pincode: address.pincode,

      // KYC
      cinNumber: kyc.cinNumber,
      panNumber: kyc.panNumber,
      gstNumber: kyc.gstNumber,
      notes: kyc.notes,
      kycStatus: kyc.kycStatus ?? 1,

      // Bank
      bankName: bank.bankName,
      accountHolderName: bank.accountHolderName,
      accountNumber: bank.accountNumber,
      ifscOrSwiftCode: bank.ifscOrSwiftCode,
    });
  }

  submit() {
    if (this.clientForm.invalid) {
      this.clientForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    const val = this.clientForm.getRawValue();

    // Mapping UI to C# Request Model (Wrapping address in a List)
    const payload: any = {
      id: this.isEdit ? val.id : null,
      name: val.name,
      company: val.company,
      phoneNumber: val.phoneNumber,
      email: val.email,

      address: {
        street: val.street,
        area: val.area,
        city: val.city,
        state: val.state,
        country: val.country,
        pincode: Number(val.pincode),
      },

      kyc: {
        // ❌ DO NOT SEND ClientId
        kycStatus: Number(val.kycStatus),
        cinNumber: val.cinNumber,
        panNumber: val.panNumber,
        gstNumber: val.gstNumber,
        notes: val.notes,

        bank: {
          bankName: val.bankName,
          accountHolderName: val.accountHolderName,
          accountNumber: val.accountNumber,
          ifscOrSwiftCode: val.ifscOrSwiftCode,
        },
      },
    };

    const request$ = this.isKyc
      ? this.clientService.update(payload) // Always update when adding KYC
      : this.isEdit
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
