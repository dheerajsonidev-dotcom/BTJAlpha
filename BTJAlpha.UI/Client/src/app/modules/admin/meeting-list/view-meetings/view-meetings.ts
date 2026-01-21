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
meetingStatus:any; 

ngOnInit(){
    // this.clientId = this.route.snapshot.paramMap.get('clientId');
 
  this.meeting = history.state?.meeting;
  if(this.meeting!=null)
    this.loading=false;
  // debugger

  if(this.meeting.status === 0)
    this.meetingStatus='Completed';
  if(this.meeting.status === 1)
    this.meetingStatus='Needs Rescheduling';
  if(this.meeting.status === 2)
    this.meetingStatus='Scheduled';
  if(this.meeting.status === 3)
    this.meetingStatus='Cancelled';
  
}
}
