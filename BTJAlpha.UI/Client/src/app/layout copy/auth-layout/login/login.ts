import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';
import { Roles } from '../../../shared/constants/role.constant';
import { MessageService } from 'primeng/api';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss',
  providers: [MessageService],
})
export class Login {
  loginForm!: FormGroup;
  loading = false;
  error = '';
  private toast = inject(MessageService);
  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.initForm();
  }

  private initForm() {
    this.loginForm = this.fb.group({
      userName: ['', [Validators.required]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      remember: [false],
    });
  }

  get f() {
    return this.loginForm.controls;
  }

  login() {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    this.error = '';

    const input = this.loginForm.value;
    this.auth.login(input).subscribe({
      next: (res: { succeeded: boolean; messages: string }) => {
        this.loading = false;
        debugger;
        if (!res.succeeded) {
          this.error = res.messages || 'Invalid credentials';
          return;
        }

        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
        const role = this.auth.getRole();

        if (returnUrl) {
          this.router.navigateByUrl(returnUrl);
        } else if (role === Roles.Admin) {
          this.router.navigate(['/admin']);
        } else {
          this.router.navigate(['/']);
        }
        this.toast.add({
          severity: 'success',
          summary: 'Success',
          detail: `${res.messages}`,
        });
      },
      error: (err: any) => {
        debugger;
        this.loading = false;
        this.error = 'Something went wrong. Please try again.';
        this.toast.add({
          severity: 'error',
          summary: 'Error',
          detail: `${err.message || 'Login failed'}`,
        });
      },
    });
  };

  showPassword = false;

togglePassword() {
  this.showPassword = !this.showPassword;
};

}
