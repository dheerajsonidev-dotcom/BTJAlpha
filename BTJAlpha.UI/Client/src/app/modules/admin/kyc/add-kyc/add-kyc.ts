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
    clientId: ['', Validators.required],
    cinNumber: ['', Validators.required],
    panNumber: [''],
    gstNumber: [''],
    bank: this.fb.group({
      bankName: ['', Validators.required],
      accountHolderName: ['', Validators.required],
      accountNumber: ['', Validators.required],
      ifscOrSwiftCode: [''],
    }),
  });

  ngOnInit() {
    this.loadClients();

    if (this.kyc && this.isEdit) {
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
      clientId: this.kycForm.value.clientId,
      cinNumber: this.kycForm.value.cinNumber,
      panNumber: this.kycForm.value.panNumber,
      gstNumber: this.kycForm.value.gstNumber,
      bank: this.kycForm.value.bank
    };

    this.loading = true;

    const request$ = this.isEdit
      ? this.kycService.update(payload)
      : this.kycService.create(payload);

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
