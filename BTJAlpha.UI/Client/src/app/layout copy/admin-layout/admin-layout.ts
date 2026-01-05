import { Component } from '@angular/core';
import { AdminSidebar } from './admin-sidebar/admin-sidebar';
import { RouterModule } from '@angular/router';
import { AdminNavbar } from './admin-navbar/admin-navbar';

@Component({
  selector: 'app-admin-layout',
  imports: [AdminSidebar, RouterModule, AdminNavbar],
  templateUrl: './admin-layout.html',
  styleUrl: './admin-layout.scss',
})
export class AdminLayout {}
