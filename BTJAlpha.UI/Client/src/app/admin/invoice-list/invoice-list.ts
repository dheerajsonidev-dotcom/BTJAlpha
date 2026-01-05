import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TableModule } from 'primeng/table';

@Component({
  selector: 'app-invoice-list',
  imports: [CommonModule,
    TableModule,
    ButtonModule,
    CardModule,RouterLink, RouterLinkActive],
  templateUrl: './invoice-list.html',
  styleUrl: './invoice-list.scss',
})
export class InvoiceList {
 clients = [
    {
      id: 1,
      item: 'Jagannath Temple',
      detail: 'Street 12, New York, USA',
      price: '800'
    },
    {
      id: 2,
      item: 'JEE Couching',
      detail: 'Market Road, London, UK',
      price: '900'
    }
  ];

  sendInvoice(client: any) {
    console.log('Send invoice to:', client);
    alert(`Invoice page for ${client.companyName}`);
  }
}
