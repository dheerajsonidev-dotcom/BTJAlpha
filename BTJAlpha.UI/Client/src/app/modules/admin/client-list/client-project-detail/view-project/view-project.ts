import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-view-project',
  imports: [CommonModule],
  templateUrl: './view-project.html',
  styleUrl: './view-project.scss',
})
export class ViewProject {
route = inject(ActivatedRoute);
router = inject(Router)
project:any=null;
projectId:any;
loading=true;

ngOnInit(){
    this.projectId = this.route.snapshot.paramMap.get('projectId');

  this.project = history.state?.project;
  if(this.project!=null)
    this.loading=false;
  // debugger
}
}
