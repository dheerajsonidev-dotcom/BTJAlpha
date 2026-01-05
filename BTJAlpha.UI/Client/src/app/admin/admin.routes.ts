import { Routes } from '@angular/router';
import { adminGuard } from '../guard/admin-guard';
// import { adminGuard } from '../guards/admin.guard';
// import { AdminDashboardComponent } from './dashboard/admin-dashboard.component';

export const ADMIN_ROUTES: Routes = [
//   {
//     path: '',
//     component: AdminDashboardComponent,
//     canActivate: [adminGuard]
//   },
  {
    // path: 'products',
    // loadComponent: () =>
    //   import('./products/product.component')
    //     .then(c => c.ProductComponent),
    // canActivate: [adminGuard]
  }
];
