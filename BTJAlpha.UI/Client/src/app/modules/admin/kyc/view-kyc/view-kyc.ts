import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-view-kyc',
  imports: [CommonModule],
  templateUrl: './view-kyc.html',
  styleUrl: './view-kyc.scss',
})
export class ViewKyc {
route = inject(ActivatedRoute);
  router = inject(Router);

  kyc: any = null;
  kycId: any;
  loading = true;

  ngOnInit() {
    this.kycId = this.route.snapshot.paramMap.get('kycId');

    // Same pattern as invoice
    this.kyc = history.state?.kyc;

    if (this.kyc) {
      this.loading = false;
    }
  }
}
