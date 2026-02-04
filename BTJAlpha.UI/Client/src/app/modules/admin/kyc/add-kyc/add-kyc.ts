import { ChangeDetectorRef, Component, inject, Input, Output,EventEmitter } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ClientService } from '../../../../core/services/client.service';
import { KycService } from '../../../../core/services/kyc.service';
import { MessageService } from 'primeng/api';
import { CommonModule } from '@angular/common';
// import { EventEmitter } from 'stream';

@Component({
  selector: 'app-add-kyc',
  imports: [CommonModule, ReactiveFormsModule],
  providers: [MessageService],
  templateUrl: './add-kyc.html',
  styleUrl: './add-kyc.scss',
})
export class AddKyc {
 private fb = inject(FormBuilder);
  private clientService = inject(ClientService);
  private kycService = inject(KycService);
  private toast = inject(MessageService);
  private cdr = inject(ChangeDetectorRef);

  clients: any[] = [];
  loading = false;

  @Input() isEdit = false;
  @Input() kyc: any | null = null;
  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();
 

  kycForm = this.fb.group({
    id: [null],
    clientId: ['', Validators.required],
   cinNumber: ['',
                [
                  Validators.required,
                  Validators.minLength(21),
                  Validators.maxLength(21),
                  Validators.pattern(/^[LU]\d{5}[A-Z]{2}\d{4}[A-Z]{3}\d{6}$/)
                ]
              ],
      panNumber: [
        '',
        [
          Validators.required,
          Validators.minLength(10),
          Validators.maxLength(10),
          Validators.pattern(/^[A-Z]{5}[0-9]{4}[A-Z]$/)
        ]
      ],
     gstNumber: [
        '',
        [
          Validators.required,
          Validators.minLength(15),
          Validators.maxLength(15),
          Validators.pattern(/^\d{2}[A-Z]{5}\d{4}[A-Z][1-9A-Z]Z[0-9A-Z]$/)
        ]
      ],
    kycStatus: [1, Validators.required], // 👈 Default = Pending
    notes: ['',Validators.required],
    bank: this.fb.group({
      bankName: ['', Validators.required],
      accountHolderName: ['', Validators.required],
      accountNumber: ['', Validators.required],
      ifscOrSwiftCode: ['',Validators.required],
    }),
  });

  kycStatusOptions = [
  { label: 'Pending', value: 1 },
  { label: 'Approved', value: 2 },
  { label: 'Rejected', value: 3 },
  { label: 'Re-upload Required', value: 4 }
];


  ngOnInit() {
    this.loadClients();

    if (this.kyc && this.isEdit) {
      debugger
      this.kycForm.patchValue(this.kyc);
    }
  }

  loadClients() {
    this.clientService.getAll({ pageNumber: 1, pageSize: 100 }).subscribe(res => {
      if (res.succeeded) {
        this.clients = res.data.data;
        this.cdr.detectChanges();
      }
    });
  }

  submit() {
    if (this.kycForm.invalid) {
      this.kycForm.markAllAsTouched();
      return;
    }

    const payload = {
      id: this.kycForm.value.id,
      clientId: this.kycForm.value.clientId,
      cinNumber: this.kycForm.value.cinNumber,
      panNumber: this.kycForm.value.panNumber,
      gstNumber: this.kycForm.value.gstNumber,
      kycStatus: this.kycForm.value.kycStatus, // 👈 enum number
      notes: this.kycForm.value.notes,
      bank: this.kycForm.value.bank
    };

    this.loading = true;

    const request$ = this.isEdit
      ? this.kycService.update(payload)
      : this.kycService.create(payload);
debugger
    request$.subscribe({
      next: () => {
        this.toast.add({
          severity: 'success',
          summary: 'Success',
          detail: `KYC ${this.isEdit ? 'updated' : 'created'} successfully`,
        });
        // this.loading = false;
        this.saved.emit();
        this.close();
      },
      error: () => {
        this.loading = false;
        this.toast.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to save KYC',
        });
      }
    });
  }

  reset() {
    this.kycForm.reset();
  }
      close() {
      this.kycForm.reset();
      this.closed.emit();
    }
}
