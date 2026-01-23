import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-view-slip',
  imports: [CommonModule],
  templateUrl: './view-slip.html',
  styleUrl: './view-slip.scss',
})
export class ViewSlip {
 route = inject(ActivatedRoute);
  router = inject(Router);

  slip: any = null;
  loading = true;

  ngOnInit() {
    this.slip = history.state?.slip;

    if (this.slip) {
      this.loading = false;
    }
  }
}
