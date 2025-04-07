import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

// Importa los componentes de features
import { LoginComponent } from './features/auth/login.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { UserListComponent } from './features/users/user-list.component';
import { UserCreateComponent } from './features/users/user-create.component';
import { FileUploadComponent } from './features/files/file-upload.component';
import { FileListComponent } from './features/files/file-list.component';
import { AwsDashboardComponent } from './features/aws/aws-dashboard.component';
import { AwsLaunchComponent } from './features/aws/aws-launch.component';
import { RegisterComponent } from './features/auth/register.component';

// Importa las guardas 
import { AuthGuard } from './core/auth.guard';

const routes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full', canActivate: [AuthGuard] },
  { path: 'login', component: LoginComponent },
  { path: 'dashboard', component: DashboardComponent, canActivate: [AuthGuard] },

  // Rutas de Usuarios
  { path: 'users', component: UserListComponent, canActivate: [AuthGuard] },
  { path: 'users/create', component: UserCreateComponent, canActivate: [AuthGuard] },
  { path: 'register', component: RegisterComponent },

  // Rutas de Archivos
  { path: 'files', component: FileListComponent, canActivate: [AuthGuard] },
  { path: 'files/upload', component: FileUploadComponent, canActivate: [AuthGuard] },

  // Rutas de AWS
  { path: 'aws', component: AwsDashboardComponent, canActivate: [AuthGuard] },
  { path: 'aws/launch', component: AwsLaunchComponent, canActivate: [AuthGuard] },

  // Cualquier otra ruta redirige al dashboard
  { path: '**', redirectTo: '/dashboard' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
