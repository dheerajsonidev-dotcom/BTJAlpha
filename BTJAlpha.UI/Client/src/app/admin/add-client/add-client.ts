import { CommonModule, NgIf } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-add-client',
  imports: [CommonModule,ReactiveFormsModule],
  templateUrl: './add-client.html',
  styleUrl: './add-client.scss',
})
export class AddClient {
 clientForm: FormGroup;

  constructor(private fb: FormBuilder) {
    this.clientForm = this.fb.group({
      companyName: ['', Validators.required],
      address: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]]
    });
  }

  saveClient() {
    if (this.clientForm.invalid) {
      this.clientForm.markAllAsTouched();
      return;
    }

    console.log('Client Details:', this.clientForm.value);
    alert('Client details saved successfully!');
  }
}
