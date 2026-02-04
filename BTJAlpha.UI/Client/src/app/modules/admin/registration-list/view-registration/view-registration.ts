import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-view-registration',
  imports: [CommonModule],
  templateUrl: './view-registration.html',
  styleUrl: './view-registration.scss',
})
export class ViewRegistration {
 route = inject(ActivatedRoute);

  student: any = null;
  loading = true;

  ngOnInit() {
    // Same pattern as KYC view
    debugger
    this.student = history.state?.student;

    if (this.student) {
      this.loading = false;
    }
  }

  /** ✅ Pending Fee Calculation */
  get pendingFee(): number {
    const total = Number(this.student?.totalFee) || 0;
    const paid = Number(this.student?.paidFee) || 0;
    return total - paid;
  }
}
