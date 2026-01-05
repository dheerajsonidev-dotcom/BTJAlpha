import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TableModule } from 'primeng/table';

@Component({
  selector: 'app-client-list',
  imports: [CommonModule,
    TableModule,
    ButtonModule,
    CardModule,RouterLink, RouterLinkActive],
  templateUrl: './client-list.html',
  styleUrl: './client-list.scss',
})
export class ClientList {
 clients = [
    {
      id: 1,
      companyName: 'ABC Company',
      address: 'Street 12, New York, USA',
      email: 'client@abc.com'
    },
    {
      id: 2,
      companyName: 'XYZ Seller',
      address: 'Market Road, London, UK',
      email: 'xyz@seller.com'
    }
  ];

  sendInvoice(client: any) {
    console.log('Send invoice to:', client);
    alert(`Invoice page for ${client.companyName}`);
  }
}
