import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-view-leads',
  imports: [CommonModule],
  templateUrl: './view-leads.html',
  styleUrl: './view-leads.scss',
})
export class ViewLeads {
route = inject(ActivatedRoute);
  router = inject(Router);

  lead: any = null;
  loading = true;
  leadStatus = '';

  ngOnInit() {
    this.lead = history.state?.lead;

    if (this.lead) {
      this.loading = false;
      this.mapStatus(this.lead.status);
    }
  }

  mapStatus(status: number) {
    switch (status) {
      case 0:
        this.leadStatus = 'New';
        break;
      case 1:
        this.leadStatus = 'Contacted';
        break;
      case 2:
        this.leadStatus = 'Qualified';
        break;
      case 3:
        this.leadStatus = 'Lost';
        break;
      default:
        this.leadStatus = '-';
    }
  }
}
