import { Routes } from '@angular/router';
import { ClientList } from '../../modules/admin/client-list/client-list';
import { Invoice } from '../../modules/admin/invoice-list/invoice/invoice';
import { InvoiceList } from '../../modules/admin/invoice-list/invoice-list';
import { AddClient } from '../../modules/admin/client-list/add-client/add-client';
import { ClientProjectDetail } from '../../modules/admin/client-list/client-project-detail/client-project-detail';
import { MeetingList } from '../../modules/admin/meeting-list/meeting-list';
import { AddMeeting } from '../../modules/admin/meeting-list/add-meeting/add-meeting';
import { ViewProject } from '../../modules/admin/client-list/client-project-detail/view-project/view-project';
import { ViewMeetings } from '../../modules/admin/meeting-list/view-meetings/view-meetings';
import { ViewInvoice } from '../../modules/admin/invoice-list/view-invoice/view-invoice';
import { HelpSupport } from '../../modules/admin/help-support/help-support';
import { Setting } from '../../modules/admin/setting/setting';
import { LeadsList } from '../../modules/admin/leads-list/leads-list';
import { ViewLeads } from '../../modules/admin/leads-list/view-leads/view-leads';
import { AddLeads } from '../../modules/admin/leads-list/add-leads/add-leads';
import { SalarySlipList } from '../../modules/admin/salary-slip-list/salary-slip-list';
import { ViewSlip } from '../../modules/admin/salary-slip-list/view-slip/view-slip';
import { AddSlip } from '../../modules/admin/salary-slip-list/add-slip/add-slip';
// import { Kyc } from '../../modules/admin/kyc/kyc';
// import { ViewKyc } from '../../modules/admin/kyc/view-kyc/view-kyc';
// import { AddKyc } from '../../modules/admin/kyc/add-kyc/add-kyc';
import { RegistrationList } from '../../modules/admin/registration-list/registration-list';
import { ViewRegistration } from '../../modules/admin/registration-list/view-registration/view-registration';
import { AddRegistration } from '../../modules/admin/registration-list/add-registration/add-registration';
import { Kyc } from '../../modules/admin/kyc/kyc';
import { ViewKyc } from '../../modules/admin/kyc/view-kyc/view-kyc';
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
    path: '',
    redirectTo: 'client-list',
    pathMatch: 'full',
  },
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
    path: 'view-project/:projectId',
    title: 'Project Detail | Admin',
    component: ViewProject,
  },
  {
    path: 'view-invoice/:invoiceId',
    title: 'Invoice Detail | Admin',
    component: ViewInvoice,
  },
  {
    path: 'view-meetings/:meetingId',
    title: 'Meetings Details | Admin',
    component: ViewMeetings,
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
  {
    path: 'help-support',
    title: 'Help Support | Admin',
    component: HelpSupport,
  },
  {
    path: 'setting',
    title: 'Setting | Admin',
    component: Setting,
  },
  {
    path: 'leads-list',
    title: 'Leads | Admin',
    component: LeadsList,
  },
  {
    path: 'view-leads/:leadId',
    title: 'Leads Detail | Admin',
    component: ViewLeads,
  },
  {
    path: 'add-leads',
    title: 'Add Leads | Admin',
    component: AddLeads,
  },
  {
    path: 'slip-list',
    title: 'Salary Slip | Admin',
    component: SalarySlipList,
  },
  {
    path: 'view-slip/:slipId',
    title: 'Salary Slip Detail | Admin',
    component: ViewSlip,
  },
  {
    path: 'add-slip',
    title: 'Add Salary Slip | Admin',
    component: AddSlip,
  },
  {
    path: 'kyc-list',
    title: 'KYC | Admin',
    component: Kyc,
  },
  {
    path: 'kyc-view/:kycId',
    title: 'KYC Detail | Admin',
    component: ViewKyc,
  },
  // {
  //   path: 'kyc-list',
  //   title: 'KYC | Admin',
  //   component: Kyc,
  // },
  // {
  //   path: 'kyc-view/:kycId',
  //   title: 'KYC Detail | Admin',
  //   component: ViewKyc,
  // },
  // {
  //   path: 'add-kyc',
  //   title: 'Add KYC | Admin',
  //   component: AddKyc,
  // },
  {
    path: 'registration-list',
    title: 'Student Registraion | Admin',
    component: RegistrationList,
  },
  {
    path: 'registration-view/:kycId',
    title: 'Student Registraion Detail | Admin',
    component: ViewRegistration,
  },
  {
    path: 'add-registration',
    title: 'Add Student Registraion | Admin',
    component: AddRegistration,
  },
] as Routes;
