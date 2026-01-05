import { Component } from '@angular/core';
import { UserHeader } from './user-header/user-header';
import { UserFooter } from './user-footer/user-footer';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-user-layout',
  imports: [UserHeader, UserFooter, RouterModule,],
  templateUrl: './user-layout.html',
  styleUrl: './user-layout.scss',
})
export class UserLayout {}
