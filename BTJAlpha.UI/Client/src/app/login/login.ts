import { Component } from '@angular/core';
// import { Router } from 'express';
import { AuthService } from '../service/auth';
import { Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-login',
  imports: [RouterModule,FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
username = '';
  password = '';
  error = '';
  loading = true;
  email = '';

  constructor(private auth: AuthService, private router: Router) {}

  login() {
    // const success = this.auth.login(this.username, this.password);
    // if (success) {
    //   this.router.navigate(['/admin/dashboard']);
    // } else {
    //   this.error = 'Invalid credentials';
    // }
     const success = this.auth.login(this.username, this.password);

    if (success) {
      alert('Login successful! Admin pages coming soon.');
      // later → this.router.navigate(['/admin']);
    } else {
      this.error = 'Invalid email or password';
    }
  }
  }
