import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, Input, Output, EventEmitter } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { RegistrationService } from '../../../../core/services/registration.service';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-add-registration',
  imports: [CommonModule, ReactiveFormsModule],
  providers: [MessageService],
  templateUrl: './add-registration.html',
  styleUrl: './add-registration.scss',
})
export class AddRegistration {
 private fb = inject(FormBuilder);
  private service = inject(RegistrationService);
  private toast = inject(MessageService);
  private cdr = inject(ChangeDetectorRef);

  loading = false;

  @Input() isEdit = false;
  @Input() registration: any | null = null;

  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();
constructor(private http: HttpClient) {}

registrationForm = this.fb.group({
  id: [null],
  addressId:[null],
  studentName: ['', [Validators.required, Validators.minLength(3)]],
  collegeName: ['', Validators.required],
  stream: ['', Validators.required],
  passingYear: [
    '',
    [Validators.required, Validators.min(2000), Validators.max(2100)],
  ],
  course: ['', Validators.required],
  notes: [''],

  totalFee: ['', [Validators.required, Validators.min(0)]],
  paidFee: ['', [Validators.required, Validators.min(0)]],

  // 🔥 NESTED ADDRESS OBJECT
  address: this.fb.group({
    id: [null],
    street: ['', Validators.required],
    area: [''],
    city: ['', Validators.required],
    state: ['', Validators.required],
    country: ['India', Validators.required],
    pincode: ['',
    [
      Validators.required,
      Validators.pattern(/^[1-9][0-9]{5}$/) // 🇮🇳 Indian Pincode
    ]],
  }),
});

fetchCityState(pincode: string) {
  this.http.get<any>(`/pincode/${pincode}`).subscribe({
    next: (res) => {
      if (res[0]?.Status === 'Success') {
        const postOffice = res[0].PostOffice[0];

        this.registrationForm.patchValue({
          address: {
            city: postOffice.District,
            state: postOffice.State,
            country: 'India',
          },
        });

        this.registrationForm
          .get('address.pincode')
          ?.setErrors(null);
      } else {
        this.setInvalidPincode();
      }
    },
    error: () => this.setInvalidPincode(),
  });
}

setInvalidPincode() {
  this.clearCityState();
  this.registrationForm
    .get('address.pincode')
    ?.setErrors({ invalidPincode: true });
}

clearCityState() {
  this.registrationForm.patchValue({
    address: {
      city: '',
      state: '',
    },
  });
}


  ngOnInit() {
    if (this.registration && this.isEdit) {
      debugger
    this.registrationForm.patchValue({
      id: this.registration.id,
      addressId: this.registration.address?.id,
      studentName: this.registration.studentName,
      collegeName: this.registration.collegeName,
      stream: this.registration.stream,
      passingYear: this.registration.passingYear,
      course: this.registration.course,
      notes: this.registration.notes,
      totalFee: this.registration.totalFee,
      paidFee: this.registration.paidFee,

      address: {
        id: this.registration.address?.id,        // ✅ KEY LINE
        street: this.registration.address?.street,
        area: this.registration.address?.area,
        city: this.registration.address?.city,
        state: this.registration.address?.state,
        country: this.registration.address?.country,
        pincode: this.registration.address?.pincode,
      },
    });
  }
      this.registrationForm
    .get('address.pincode')
    ?.valueChanges.subscribe((pincode: string | null) => {
      if (pincode && pincode.length === 6) {
        this.fetchCityState(pincode);
      } else {
        this.clearCityState();
      }
    });
    
    this.registrationForm
    .get('address.pincode')
    ?.valueChanges.subscribe((pincode: string | null) => {
      if (pincode && pincode.length === 6) {
        this.fetchCityState(pincode);
      } else {
        this.clearCityState();
      }
    });
    // 🔥 Auto-calculate Remaining Fee
    this.registrationForm.valueChanges.subscribe(() => {
      this.cdr.detectChanges();
    });
  }

  /** UI ONLY – not sent to backend */
  get remainingFee(): number {
    const total = Number(this.registrationForm.value.totalFee || 0);
    const paid = Number(this.registrationForm.value.paidFee || 0);
    return Math.max(total - paid, 0);
  }

  submit() {
    debugger
    if (this.registrationForm.invalid) {
      this.registrationForm.markAllAsTouched();
      return;
    }

 const formValue = this.registrationForm.getRawValue(); // ✅ IMPORTANT
  const addressValue = this.registrationForm.get('address')!.value; // ✅ NOT undefined

  const payload = {
    id: formValue.id,
    addressId: addressValue.id ?? null, 
    studentName: formValue.studentName,
    collegeName: formValue.collegeName,
    stream: formValue.stream,
    passingYear: formValue.passingYear,
    course: formValue.course,
    notes: formValue.notes,
    totalFee: formValue.totalFee,
    paidFee: formValue.paidFee,

    address: {
      id: addressValue.id ?? null,          // ✅ EXISTING ADDRESS ID
      street: addressValue.street,
      area: addressValue.area,
      city: addressValue.city,
      state: addressValue.state,
      country: addressValue.country,
      pincode: Number(addressValue.pincode),
    },
  };

    this.loading = true;

    const request$ = this.isEdit
      ? this.service.update(payload)
      : this.service.create(payload);

    request$.subscribe({
      next: () => {
        this.toast.add({
          severity: 'success',
          summary: 'Success',
          detail: `Registration ${this.isEdit ? 'updated' : 'created'} successfully`,
        });
        this.saved.emit();
        this.close();
      },
      error: () => {
        this.loading = false;
        this.toast.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to save registration',
        });
      },
    });
  }

  reset() {
    this.registrationForm.reset();
  }

  close() {
    this.registrationForm.reset();
    this.closed.emit();
  }
}
