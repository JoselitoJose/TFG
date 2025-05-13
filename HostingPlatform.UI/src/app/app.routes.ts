import { Routes } from '@angular/router';
import { LoginComponent } from './features/auth/login.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { UserListComponent } from './features/users/user-list.component';
import { UserCreateComponent } from './features/users/user-create.component';
import { FileUploadComponent } from './features/files/file-upload.component';
import { FileListComponent } from './features/files/file-list.component';
import { AwsDashboardComponent } from './features/aws/aws-dashboard.component';
import { AwsLaunchComponent } from './features/aws/aws-launch.component';
import { AuthGuard } from './core/auth.guard';
import { RegisterComponent } from './features/auth/register.component';
import { ArchivosComponent } from './features/files/archivos.component';

export const appRoutes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'dashboard', component: DashboardComponent, canActivate: [AuthGuard] },
  { path: 'users', component: UserListComponent, canActivate: [AuthGuard] },
  { path: 'users/create', component: UserCreateComponent, canActivate: [AuthGuard] },
  { path: 'register', component: RegisterComponent },
  { path: 'files/upload', component: FileUploadComponent, canActivate: [AuthGuard] },
  { path: 'files', component: FileListComponent, canActivate: [AuthGuard] },
  { path: 'archivos', component: ArchivosComponent, canActivate: [AuthGuard] },
  { path: 'aws', component: AwsDashboardComponent, canActivate: [AuthGuard] },
  { path: 'aws/launch', component: AwsLaunchComponent, canActivate: [AuthGuard] },
  { path: '**', redirectTo: '/dashboard' }
];

