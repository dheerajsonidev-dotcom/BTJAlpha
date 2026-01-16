import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { MessageService } from 'primeng/api';
import { ActivatedRoute } from '@angular/router';
import { AddProject } from './add-project/add-project';
import { ClientService } from '../../../../core/services/client.service';
import { ProjectService } from '../../../../core/services/project.service';
import { PagingRequestModel } from '../../../../core/models/PagingRequestModel.models';

interface Client {
  id: number;
  company: string;
  address: string;
  email: string;
}

interface Project {
  id: number;
  clientId: number;
  name: string;
  description: string;
  price: number;
}

@Component({
  selector: 'app-client-project-detail',
  imports: [CommonModule, AddProject],
  templateUrl: './client-project-detail.html',
  styleUrl: './client-project-detail.scss',
  providers: [MessageService],
})
export class ClientProjectDetail {
  visible = false;
  isEdit = false;
  selectedProject!: any;

  clientService = inject(ClientService);
  projectService = inject(ProjectService);
  route = inject(ActivatedRoute);
  private cdr = inject(ChangeDetectorRef);
  private toast = inject(MessageService);

  clientId: any;
  pagingRequest: PagingRequestModel = {
    pageNumber: 1,
    pageSize: 10,
  };
  projects: any[] = [];
  clients: any[] = [];
  client: any;

  loading = true;

  /** ---------------- CLIENT DATA ---------------- */
  // clients: Client[] = [
  //   {
  //     id: 1,
  //     company: 'ABC Company',
  //     address: 'Street 12, New York, USA',
  //     email: 'client@abc.com',
  //   },
  //   {
  //     id: 2,
  //     company: 'XYZ Seller',
  //     address: 'Market Road, London, UK',
  //     email: 'xyz@seller.com',
  //   },
  // ];

  /** ---------------- PROJECT DATA ---------------- */
  // projects: Project[] = [
  //   {
  //     id: 1,
  //     clientId: 1,
  //     name: 'Website Development',
  //     description: 'Corporate website with admin panel',
  //     price: 1200,
  //   },
  //   {
  //     id: 2,
  //     clientId: 1,
  //     name: 'SEO Optimization',
  //     description: 'Google ranking & performance improvement',
  //     price: 600,
  //   },
  // ];

  /** Selected client (normally from route param) */
  selectedClientId = 1;

  ngOnInit() {
    debugger;
    this.selectedClient;
    this.clientId = this.route.snapshot.paramMap.get('clientId');
    this.loadClients();
    this.loadProjects();
  }
  get selectedClient(): Client | undefined {
    debugger;
    return this.clients.find((c) => c.id === this.selectedClientId);
  }

  get clientProjects(): Project[] {
    return this.projects.filter((p) => p.clientId === this.selectedClientId);
  }

  addProject() {
    alert('Add Project clicked');
  }

  viewProject(project: Project) {
    console.log('View project:', project);
  }

  deleteProject(project: Project) {
    console.log('Delete project:', project);
  }

  /**
   * Load clients from API with pagination
   */
  loadClients(): void {
    this.loading = true;

    this.clientService.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        debugger;
        if (res.succeeded) {
          this.clients = res.data.data;
          this.client = this.clients.find((c) => c.id === this.clientId)!;
          // this.totalRecords = res.totalRecords;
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
   * Open drawer for new client
   */
  openNew(): void {
    debugger;
    this.isEdit = false;
    this.visible = true;
  }

  /**
   * Open drawer for edit
   */
  editClient(invoice: any): void {
    this.isEdit = true;
    this.selectedProject = { ...invoice };
    this.visible = true;
  }
  /**
   * After save callback
   */
  onSaved(): void {
    this.visible = false;
    // this.loadMeetings();
  }
  /**
   * Load projects from API with pagination
   */
  loadProjects(): void {
    this.loading = true;

    this.projectService.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        debugger;
        if (res.succeeded) {
          // this.client = this.clients.find((c) => c.id === this.clientId)!;
          this.projects = res.data.data;
          // this.client = this.clients.find((c) => c.id === this.clientId)!;
          // this.totalRecords = res.totalRecords;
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
}
