import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-view-invoice',
  imports: [CommonModule],
  templateUrl: './view-invoice.html',
  styleUrl: './view-invoice.scss',
})
export class ViewInvoice {
route = inject(ActivatedRoute);
router = inject(Router)
invoice:any=null;
invoiceId:any;
loading=true;

ngOnInit(){
  this.invoiceId = this.route.snapshot.paramMap.get('invoiceId');

  this.invoice = history.state?.invoice;
  if(this.invoice!=null)
    this.loading=false;
  // debugger
}
}
