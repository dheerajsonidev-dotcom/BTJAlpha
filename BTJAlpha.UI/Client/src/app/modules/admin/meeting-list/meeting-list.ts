import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Router } from '@angular/router';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DrawerModule } from 'primeng/drawer';
import { DialogModule } from 'primeng/dialog';
import { AddClient } from '../client-list/add-client/add-client';
import { AddMeeting } from './add-meeting/add-meeting';
import { ClientService } from '../../../core/services/client.service';
import { PagingRequestModel } from '../../../core/models/PagingRequestModel.models';
import { MeetingService } from '../../../core/services/meeting.srvice';
import { ProjectService } from '../../../core/services/project.service';

@Component({
  selector: 'app-meeting-list',
  imports: [
    FormsModule,
    CommonModule,
    TableModule,
    ButtonModule,
    CardModule,
    DrawerModule,
    DialogModule,
    AddMeeting,
  ],
  providers: [
    ConfirmationService, // ✅ FIX
    MessageService, // ✅ FIX
  ],
  templateUrl: './meeting-list.html',
  styleUrl: './meeting-list.scss',
})
export class MeetingList {
  // Drawer state
  visible = false;
  isEdit = false;
  selectedMeeting!: any;

  loading = false;
  clientSerivce = inject(ClientService);
  meetingSerivce = inject(MeetingService);
  projectSerivce = inject(ProjectService);
  private cdr = inject(ChangeDetectorRef);
  // private confirm = inject(ConfirmationService);
  private toast = inject(MessageService);
  private router = inject(Router);
  clients: any;
  meetings: any;
  projects: any;

  // Pagination
  pageIndex = 0;
  pageSize = 10;
  totalRecords = 0;
  // Pagination + filter state
  pagingRequest: PagingRequestModel = {
    pageNumber: 1,
    pageSize: 10,
  };

  // ---------------- CLIENTS ----------------
  // clients = [
  //   { id: 1, name: 'ABC Company' },
  //   { id: 2, name: 'XYZ Seller' },
  // ];

  // ---------------- PROJECTS ----------------
  // projects = [
  //   { id: 1, clientId: 1, name: 'Invoice System' },
  //   { id: 2, clientId: 1, name: 'Admin Dashboard' },
  //   { id: 3, clientId: 2, name: 'E-commerce App' },
  // ];

  selectedClientId: string | null = null;
  selectedProjectId: string | null = null;

  // get filteredProjects() {
  //   return this.projects.filter((p) => p.clientId === this.selectedClientId);
  // }

  // ---------------- MEETINGS ----------------
  // meetings = [
  //   {
  //     title: 'Requirement Discussion',
  //     client: 'ABC Company',
  //     project: 'Invoice System',
  //     date: '2026-01-15',
  //     status: 'Pending',
  //   },
  //   {
  //     title: 'UI Review',
  //     client: 'XYZ Seller',
  //     project: 'E-commerce App',
  //     date: '2026-01-10',
  //     status: 'Completed',
  //   },
  // ];

  // get pendingMeetingsCount(): number {
  //   return this.meetings.filter((m) => m.status === 'Pending').length;
  // }

  ngOnInit() {
    this.loadClients();
    // this.loadMeetings();
  }
  /**
   * Load clients from API with pagination
   */
  loadClients(): void {
    this.loading = true;

    this.clientSerivce.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        debugger;
        if (res.succeeded) {
          this.clients = res.data.data;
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
   * Open drawer for new invoice
   */
  openNew(): void {
    debugger;
    this.isEdit = false;
    this.visible = true;
  }
  /**
   * Open drawer for edit
   */
  editMeeting(invoice: any): void {
    this.isEdit = true;
    this.selectedMeeting = { ...invoice };
    this.visible = true;
  }
  /**
   * After save callback
   */
  onSaved(): void {
    this.visible = false;
    // this.loadMeetings();
  }
  loadMeetings() {
    this.loading = true;
    this.pagingRequest.clientId = this.selectedClientId;
    this.pagingRequest.projectId = this.selectedProjectId;
    debugger
    this.meetingSerivce.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        debugger;
        if (res.succeeded) {
          this.meetings = res.data.data;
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
  viewMeeting(meeting: any): void {
    this.router.navigate(['/admin/view-meetings', meeting.id], {
      state: { meeting }
    });
  };

  /**
   * Load projects from API with pagination
   */
  loadProjects( clientId:any): void {
    debugger
    this.loading = true;
    this.pagingRequest.clientId = clientId;
    debugger
    this.projectSerivce.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        debugger;
        if (res.succeeded) {
          this.projects = res.data.data;
          this.totalRecords = res.totalRecords;
          debugger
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

//   selectedClientId: number | null = null;
// selectedProjectId: number | null = null;
// projects: any[] = [];

onClientChange(clientId: string | null) {
  if (clientId) {
    // reset project selection
    this.selectedProjectId = null;
    this.selectedClientId = clientId;

    // load projects for selected client
    this.loadProjects(clientId);
  } else {
    // clear projects if client is deselected
    this.projects = [];
    this.selectedProjectId = null;
  }
}

onProjectChange(projectId: string | null) {
  if (projectId) {
    this.selectedProjectId = projectId;
    this.loadMeetings();
  }
}


}
