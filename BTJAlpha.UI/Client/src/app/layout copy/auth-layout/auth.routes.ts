import { Routes } from '@angular/router';
import { Login } from './login/login/login';
// import { Register } from '../../features/auth/register/register';
// import { Login } from '../../features/auth/login/login';

export default [
  {
    path: 'login',
    title: 'Login | BTJ',
    // Assumes 'export default class LoginComponent' in component file
    component: Login,
  },
  // {
  //   path: 'register', // Example of adding more routes easily
  //   title: 'Register | E-Shop',
  //   component: Register,
  // },
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full',
  },
] as Routes;
