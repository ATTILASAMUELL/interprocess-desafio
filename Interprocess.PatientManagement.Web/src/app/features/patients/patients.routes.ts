import { Routes } from '@angular/router';

export const patientsRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./patient-list/patient-list.component').then(m => m.PatientListComponent)
  },
  {
    path: 'new',
    loadComponent: () => import('./patient-form/patient-form.component').then(m => m.PatientFormComponent)
  },
  {
    path: ':id/edit',
    loadComponent: () => import('./patient-form/patient-form.component').then(m => m.PatientFormComponent)
  }
];
