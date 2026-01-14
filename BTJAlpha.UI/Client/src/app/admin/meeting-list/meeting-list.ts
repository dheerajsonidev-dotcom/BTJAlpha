import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-meeting-list',
  imports: [FormsModule,CommonModule],
  templateUrl: './meeting-list.html',
  styleUrl: './meeting-list.scss',
})
export class MeetingList {
  // ---------------- CLIENTS ----------------
  clients = [
    { id: 1, name: 'ABC Company' },
    { id: 2, name: 'XYZ Seller' },
  ];

  // ---------------- PROJECTS ----------------
  projects = [
    { id: 1, clientId: 1, name: 'Invoice System' },
    { id: 2, clientId: 1, name: 'Admin Dashboard' },
    { id: 3, clientId: 2, name: 'E-commerce App' },
  ];

  selectedClientId: number | null = null;
  selectedProjectId: number | null = null;

  get filteredProjects() {
    return this.projects.filter(
      p => p.clientId === this.selectedClientId
    );
  }

  // ---------------- MEETINGS ----------------
  meetings = [
    {
      title: 'Requirement Discussion',
      client: 'ABC Company',
      project: 'Invoice System',
      date: '2026-01-15',
      status: 'Pending',
    },
    {
      title: 'UI Review',
      client: 'XYZ Seller',
      project: 'E-commerce App',
      date: '2026-01-10',
      status: 'Completed',
    },
  ];

  get pendingMeetingsCount(): number {
    return this.meetings.filter(m => m.status === 'Pending').length;
  }

  openNew(){

  };
}
