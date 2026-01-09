import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
// import { AuthService } from '../services/auth.service';
import { Roles } from '../../shared/constants/role.constant';
import { AuthService } from '../services/auth.service';

export const RoleGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  // 1. Get the roles allowed for this route (defined in app.routes.ts)
  const expectedRoles = route.data['roles'] as Array<string>;

  // 2. Get the user's actual role
  // const userRole = auth.getRole();
  const userRole = 'Administrator'; // e.g., 'Admin' or 'User'

  // 3. Check if role matches
  if (userRole && expectedRoles.includes(userRole)) {
    return true;
  }

  // 4. Access Denied Logic
  // If they are Admin trying to access User pages, or vice versa, redirect them to their OWN home.
  if (userRole === Roles.Admin) {
    router.navigate(['/']);
  } else {
    router.navigate(['admin']);
  }

  return false;
};
