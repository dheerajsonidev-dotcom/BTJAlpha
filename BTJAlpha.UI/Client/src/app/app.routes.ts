import { Routes } from '@angular/router';
import { Login } from './login/login';
import { adminGuard } from './guard/admin-guard';
import { Invoice } from './admin/invoice/invoice';
import { AddClient } from './admin/add-client/add-client';
import { ClientList } from './admin/client-list/client-list';
import { AuthLayout } from './layout copy/auth-layout/auth-layout';
import { AdminLayout } from './layout copy/admin-layout/admin-layout';
import { UserLayout } from './layout copy/user-layout/user-layout';
import { Roles } from './shared/constants/role.constant';

export const routes: Routes = [
//     { path: 'login', component: Login },
//     { path: 'invoice', component: Invoice },
//     { path: 'add-client', component: AddClient },
//     { path: 'client-list', component: ClientList },


//   { path: '**', redirectTo: 'login' },
// ***************************************************************************

   // 1. Auth Module
  {
    path: 'auth',
    component: AuthLayout,
    // Modern syntax: No .then(m => m.routes) needed due to 'export default'
    loadChildren: () => import('./layout copy/auth-layout/auth.routes'),
  },
  { path: '', redirectTo: 'auth', pathMatch: 'full' },

  // 2. Admin Module (Lazy Loaded + Guarded)
  {
    path: 'admin',
    component: AdminLayout,
    // canActivate: [AuthGuard, RoleGuard],
     // Guards run BEFORE loading the chunk
    data: { roles: [Roles.Admin] },
    loadChildren: () => import('./layout copy/admin-layout/admin.routes'),
  },

  // 3. User Module (Lazy Loaded)
  // {
  //   path: '',
  //   component: UserLayout,
  //   canActivate: [AuthGuard],
  //   loadChildren: () => import('./layout copy/user-layout/user.routes'),
  // },
  // 4. Fallback
  {
    path: '**',
    redirectTo: 'auth/login',
  },
//    { path: 'products', component: ProductPageComponent }, 
];
