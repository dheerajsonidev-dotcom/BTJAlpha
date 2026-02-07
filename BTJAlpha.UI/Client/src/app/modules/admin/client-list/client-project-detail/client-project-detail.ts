import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { MessageService } from 'primeng/api';
import { ActivatedRoute, Router } from '@angular/router';
import { AddProject } from './add-project/add-project';
import { ClientService } from '../../../../core/services/client.service';
import { ProjectService } from '../../../../core/services/project.service';
import { PagingRequestModel } from '../../../../core/models/PagingRequestModel.models';
import { AddClient } from '../add-client/add-client';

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
  imports: [CommonModule, AddProject, AddClient],
  templateUrl: './client-project-detail.html',
  styleUrl: './client-project-detail.scss',
  providers: [MessageService],
})
export class ClientProjectDetail {
  visible = false;
  isEdit = false;
  isKyc = false;
  visibleKyc = false;
  selectedProject!: any;
  router=inject(Router);


  clientService = inject(ClientService);
  projectService = inject(ProjectService);
  route = inject(ActivatedRoute);
  private cdr = inject(ChangeDetectorRef);
  private toast = inject(MessageService);

  clientId: any;
  pagingRequest: PagingRequestModel = {
    pageNumber: 1,
    pageSize: 10,
    clientId:null,
  };
  projects: any[] = [];
  clients: any[] = [];
  client: any;

clientLoading = true;
projectLoading = true;




  ngOnInit() {
    // debugger;
    // this.selectedClient;
    this.clientId = this.route.snapshot.paramMap.get('clientId');
    this.pagingRequest.clientId = this.clientId;
    this.loadClients();
    this.loadProjects();
  }
  // get selectedClient(): Client | undefined {
  //   debugger;
  //   return this.clients.find((c) => c.id === this.selectedClientId);
  // }

  // get clientProjects(): Project[] {
  //   return this.projects.filter((p) => p.clientId === this.selectedClientId);
  // }

  // addProject() {
  //   alert('Add Project clicked');
  // }

  // viewProject(project: Project) {
  //   console.log('View project:', project);
  // }

  // deleteProject(project: Project) {
  //   console.log('Delete project:', project);
  // }

  /**
   * Load clients from API with pagination
   */
  loadClients(): void {
     this.clientLoading = true;

    this.clientService.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        debugger;
        if (res.succeeded) {
          this.clients = res.data.data;
          this.client = this.clients.find((c) => c.id === this.clientId)!;
          // this.totalRecords = res.totalRecords;
        }
         this.clientLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.clientLoading = false;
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
    // debugger;
    this.isEdit = false;
    this.visible = true;
  }

  /**
   * Open drawer for edit
   */
  editProject(project: any): void {
    this.isEdit = true;
    this.selectedProject = { ...project };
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
    this.projectLoading = true;

    this.projectService.getAll(this.pagingRequest).subscribe({
      next: (res) => {
        // debugger;
        if (res.succeeded) {
          // this.client = this.clients.find((c) => c.id === this.clientId)!;
          this.projects = res.data.data;
          // this.client = this.clients.find((c) => c.id === this.clientId)!;
          // this.totalRecords = res.totalRecords;
        }
        this.projectLoading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.projectLoading = false;
        this.toast.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to load colors',
        });
      },
    });
  }

  viewProject(project: any) {
    // debugger;
      this.router.navigate(
    ['/admin/view-project', project.id],
    {
      state: { project }
    }
  );
  }

  get hasKyc(): boolean {
  return !!this.client?.kyc;
}
get kyc() {
  return this.client?.kyc;
}

get bank() {
  return this.client?.kyc?.bank;
}

addKyc(){
 this.isKyc = true;
 this.visibleKyc = true;
}
onSavedKyc(): void {
    this.visibleKyc = false;
    // this.loadMeetings();
}

}
