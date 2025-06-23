// src/app/app-routing.module.ts
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { WelcomeComponent } from './features/welcome/welcome.component';


// Auth
import { AuthGuard } from './core/auth.guard';
import { AdminGuard } from './core/admin.guard';

import { AdminDashboardComponent } from './features/admin/admin.component';

// Layout & Public
import { LoginComponent } from './features/auth/login.component';
import { RegisterComponent } from './features/auth/register.component';

// Dashboard & Features
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { FileListComponent } from './features/files/file-list.component';
import { FileUploadComponent } from './features/files/file-upload.component';
import { AwsDashboardComponent } from './features/aws/aws-dashboard.component';
import { AwsLaunchComponent } from './features/aws/aws-launch.component';
import { UserListComponent } from './features/users/user-list.component';
import { UserCreateComponent } from './features/users/user-create.component';
import { ProfileComponent } from './features/profile/profile.component';

const routes: Routes = [
  // Páginas públicas
  { path: '', component: WelcomeComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },

  // Redirección raíz
  //{ path: '', redirectTo: '/dashboard', pathMatch: 'full' },

  {
    path: '',
    canActivate: [AuthGuard],
    children: [

      // Rutas protegidas (requieren estar autenticado)
      {
        path: 'dashboard',
        component: DashboardComponent,
        canActivate: [AuthGuard]
      },
      {
        path: 'files',
        component: FileListComponent,
        canActivate: [AuthGuard]
      },
      {
        path: 'files/upload',
        component: FileUploadComponent,
        canActivate: [AuthGuard]
      },
      {
        path: 'aws',
        component: AwsDashboardComponent,
        canActivate: [AuthGuard]
      },
      {
        path: 'aws/launch',
        component: AwsLaunchComponent,
        canActivate: [AuthGuard]
      },

      // Rutas de administración (solo para usuarios con rol admin)
      {
        path: 'users',
        component: UserListComponent,
        canActivate: [AuthGuard, AdminGuard]
      },
      {
        path: 'users/create',
        component: UserCreateComponent,
        canActivate: [AuthGuard, AdminGuard]
      },

      { path: 'profile', component: ProfileComponent, canActivate: [AuthGuard] },
    ]
  },

  {
    path: 'admin',
    component: AdminDashboardComponent,
    canActivate: [AuthGuard, AdminGuard],
    children: [
      { path: 'users', component: UserListComponent },

      // Rutas protegidas (requieren estar autenticado)
      {
        path: 'dashboard',
        component: DashboardComponent,
        canActivate: [AuthGuard]
      },
      {
        path: 'files',
        component: FileListComponent,
        canActivate: [AuthGuard]
      },
      {
        path: 'files/upload',
        component: FileUploadComponent,
        canActivate: [AuthGuard]
      },
      {
        path: 'aws',
        component: AwsDashboardComponent,
        canActivate: [AuthGuard]
      },
      {
        path: 'aws/launch',
        component: AwsLaunchComponent,
        canActivate: [AuthGuard]
      },

      // más pantallas admin…
      { path: '', redirectTo: 'users', pathMatch: 'full' }
    ]
  },

  // Wildcard: cualquier otra ruta redirige a dashboard
  { path: '**', redirectTo: '/dashboard' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
