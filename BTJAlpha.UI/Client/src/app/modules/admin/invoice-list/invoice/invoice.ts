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
  import { Router } from '@angular/router';
  import { ClientService } from '../../../../core/services/client.service';
  import { PagingRequestModel } from '../../../../core/models/PagingRequestModel.models';
  import { InvoiceService } from '../../../../core/services/invoice.service';
  import { InvoiceModel } from '../../../../core/models/client.model';
  import { ProjectService } from '../../../../core/services/project.service';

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
    projectSerivce = inject(ProjectService);
    private cdr = inject(ChangeDetectorRef);
    private confirm = inject(ConfirmationService);
    private toast = inject(MessageService);
    private router = inject(Router);
    clients1: any;
    projects: any;
    selectedClientId: string | null = null;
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
    id: [null as string | null],
    clientId: [null as string | null, Validators.required],
    projectId: [null as string | null, Validators.required],

    issueDate: [null as Date| string | null, Validators.required],
    dueDate: [new Date(0) as Date | null],

    invoiceItems: this.fb.array<FormGroup>([
      this.createItem()
    ]),
    grandTotal: [{ value: 0, disabled: true }] 
  });

  createItem(): FormGroup {
    return this.fb.group({
      id: [null],
      service: ['', Validators.required],
      detail: ['', Validators.required],
      cost: ['', [Validators.required, Validators.min(0)]],
    });
  }


    // today:any;
    // date:any;
    ngOnInit(): void {
    
      this.loadClients();
      // 🔥 Listen when client changes
    this.invoiceForm.get('clientId')?.valueChanges.subscribe((clientId) => {
      if (clientId) {
        // reset project when client changes
        this.invoiceForm.patchValue({ projectId: null });
        this.selectedClientId=clientId;
        this.loadProjects();
      } else {
        this.projects = [];
      }
    });
    
  // ✅ AUTO CALCULATE GRAND TOTAL
  this.invoiceItems.valueChanges.subscribe(() => {
    this.calculateGrandTotal();
  });
    };

    get invoiceItems(): FormArray {
      return this.invoiceForm.get('invoiceItems') as FormArray;
    }

    // clients = [
    //   { id: 1, companyName: 'ABC Company' },
    //   { id: 2, companyName: 'XYZ Seller' },
    //   { id: 3, companyName: 'Global Tech' },
    // ];


    addItem() {
      this.invoiceItems.push(this.createItem());
      this.calculateGrandTotal();
    }

    removeItem(index: number) {
      this.invoiceItems.removeAt(index);
      this.calculateGrandTotal();
    }


    get f() {
      return this.invoiceForm.controls;
    }

    ngOnChanges(changes: SimpleChanges): void {
      // debugger
    if (changes['invoice'] && this.invoice && this.isEdit) {
      this.patchInvoiceForm(this.invoice);

    }
    // debugger
  };

  toDateInput(value: Date | string  | null): Date| string | null {
    if (!value) return null;

    const date = new Date(value);
    return date.toISOString().split('T')[0]; // "2026-01-30"
  }


  patchInvoiceForm(data: InvoiceModel) {
    this.invoiceForm.patchValue({
      id: this.isEdit ? data.id : null,
      clientId: data.clientId ?? null,
      projectId: null, // 👈 TEMP clear
      issueDate: this.toDateInput(data.issueDate) ?? null,
      dueDate: data.dueDate ? new Date(data.dueDate) : null
    });

    // ✅ Load projects for selected client
    if (data.clientId) {
      this.selectedClientId = data.clientId;
      this.loadProjects();

      // ✅ Patch project AFTER projects load
      setTimeout(() => {
        this.invoiceForm.patchValue({
          projectId: data.projectId ?? null
        });
      });
    }

    // Reset invoice items
    this.invoiceItems.clear();
    data.invoiceItems?.forEach(item => {
      this.invoiceItems.push(
        this.fb.group({
          id: [data.id ?? null],
          service: [item.service, Validators.required],
          detail: [item.detail, Validators.required],
          cost: [item.cost, [Validators.required, Validators.min(0)]],
        })
      );
    });
    // debugger
    this.calculateGrandTotal();
  }




    submit() {
      // debugger;
      if (this.invoiceForm.invalid) {
        this.invoiceForm.markAllAsTouched();
        return;
      }

      this.loading = true;

      // Ensure hex code has # prefix before sending to API
      this.loading = true;

    const val = this.invoiceForm.value;

    const payload: InvoiceModel = {
      id:val.id,
      clientId: val.clientId,
      projectId: val.projectId,

      // ✅ Convert Date → ISO string (MANDATORY)
      issueDate: val.issueDate
        ? new Date(val.issueDate).toISOString()
        : '',

      dueDate: val.dueDate
        ? new Date(val.dueDate).toISOString()
        : null,

      invoiceItems: val.invoiceItems?.map((item: any) => ({
        id:  null,
        service: item.service,
        detail: item.detail,
        cost: Number(item.cost)
      }))
    };
    // debugger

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
          // debugger;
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

    /**
     * Load projects from API with pagination
     */
    loadProjects(): void {
      // debugger
      this.loading = true;
      this.pagingRequest.clientId = this.invoiceForm.value.clientId;
      this.projectSerivce.getAll(this.pagingRequest).subscribe({
        next: (res) => {
          // debugger;
          if (res.succeeded) {
            this.projects = res.data.data;
            this.totalRecords = res.totalRecords;
            // debugger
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

calculateGrandTotal(): void {
  const total = this.invoiceItems.controls.reduce((sum, group) => {
    const cost = Number(group.get('cost')?.value) || 0;
    return sum + cost;
  }, 0);

  this.invoiceForm.get('grandTotal')?.setValue(total, { emitEvent: false });
}


  }
