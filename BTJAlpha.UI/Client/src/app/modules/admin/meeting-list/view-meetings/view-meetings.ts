import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-view-meetings',
  imports: [CommonModule],
  templateUrl: './view-meetings.html',
  styleUrl: './view-meetings.scss',
})
export class ViewMeetings {
route = inject(ActivatedRoute);
router = inject(Router)
meeting:any=null;
clientId:any;
loading=true;
 
ngOnInit(){
    // this.clientId = this.route.snapshot.paramMap.get('clientId');
 
  this.meeting = history.state?.meeting;
  if(this.meeting!=null)
    this.loading=false;
  debugger
}
}
