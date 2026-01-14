import { Routes } from '@angular/router';
import { ClientList } from '../../admin/client-list/client-list';
import { Invoice } from '../../admin/invoice-list/invoice/invoice';
import { AddClient } from '../../admin/client-list/add-client/add-client';
import { InvoiceList } from '../../admin/invoice-list/invoice-list';
import { ClientProjectDetail } from '../../admin/client-list/client-project-detail/client-project-detail';
import { MeetingList } from '../../admin/meeting-list/meeting-list';
import { AddMeeting } from '../../admin/meeting-list/add-meeting/add-meeting';
// import { Dashboard } from '../../features/admin/dashboard/dashboard';
// import { Colors } from '../../features/admin/products-management/colors/colors';
// import { Brands } from '../../features/admin/products-management/brands/brands';
// import { Categories } from '../../features/admin/products-management/categories/categories';
// import { Sizes } from '../../features/admin/products-management/sizes/sizes';
// import { Fabrics } from '../../features/admin/products-management/fabric/fabric';
// import { ProductPage } from 'app/features/admin/products-management/product/product';
// import { AdminDetailPage } from 'app/features/admin/products-management/product/detail-page/admin-detail-page';

export default [
  {
    path: 'client-list',
    title: 'Client list | Admin',
    component: ClientList,
  },
  {
    path: 'invoice',
    title: 'Invoice | Admin',
    component: Invoice,
  },
  {
    path: 'invoice-list',
    title: 'Invoice List | Admin',
    component: InvoiceList,
  },
  {
    path: 'add-client',
    title: 'Add Client | Admin',
    component: AddClient,
  },
  {
    path: 'client-project/:clientId',
    title: 'Client Projects | Admin',
    component: ClientProjectDetail,
  },
    {
    path: 'meeting-list',
    title: 'Client Meetings | Admin',
    component: MeetingList,
  },
   {
    path: 'add-meeting',
    title: 'Add Meetings | Admin',
    component: AddMeeting,
  },

  // {
  //   path: 'dashboard',
  //   title: 'Dashboard | Admin',
  //   component: Dashboard,
  // },

  // {
  //   path: 'colors',
  //   title: 'Colros | Admin',
  //   component: Colors,
  // },
  // {
  //   path: 'brands',
  //   title: 'Brand | Admin',
  //   component: Brands,
  // },
  // {
  //   path: 'categories',
  //   title: 'Category | Admin',
  //   component: Categories,
  // },
  //     {
  //   path: 'sizes',
  //   title: 'Sizes | Admin',
  //   component: Sizes,
  // },
  // {
  //   path: 'fabrics',
  //   title: 'Fabrics | Admin',
  //   component: Fabrics,
  // },
  // {
  //   path: 'product',
  //   title: 'Product | Admin',
  //   component: ProductPage,
  // },
  // {
  //     path: 'product/:id',
  //     title: 'Detail Page | Admin',
  //     component: AdminDetailPage,
  //   },
] as Routes;
