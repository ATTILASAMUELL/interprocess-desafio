import { Routes } from '@angular/router';

export const attendancesRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./attendance-list/attendance-list.component').then(m => m.AttendanceListComponent)
  },
  {
    path: 'new',
    loadComponent: () => import('./attendance-form/attendance-form.component').then(m => m.AttendanceFormComponent)
  },
  {
    path: ':id/edit',
    loadComponent: () => import('./attendance-form/attendance-form.component').then(m => m.AttendanceFormComponent)
  }
];
