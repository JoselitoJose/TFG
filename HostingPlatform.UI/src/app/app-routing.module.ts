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
import { UsuariosComponent } from './features/users/usuarios.component';
import { ArchivosComponent } from './features/files/archivos.component';
//import { AwsComponent } from './features/aws/aws.component';   -->> no lo estoy usando ahora

// Importa las guardas 
import { AuthGuard } from './core/auth.guard';


export const routes: Routes = [
  // públicas
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },

  // redirect raíz
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },

  // protegidas
  { path: 'dashboard', component: DashboardComponent, canActivate: [AuthGuard], data: { animation: 'DashboardPage' } },
  { path: 'usuarios', component: UsuariosComponent, canActivate: [AuthGuard] },
  { path: 'users', component: UserListComponent, canActivate: [AuthGuard] },
  { path: 'users/create', component: UserCreateComponent, canActivate: [AuthGuard] },
  { path: 'files', component: FileListComponent, canActivate: [AuthGuard] },
  { path: 'files/upload', component: FileUploadComponent, canActivate: [AuthGuard] },
  { path: 'archivos', component: ArchivosComponent, canActivate: [AuthGuard], data: { animation: 'FilesPage' } },
  //{ path: 'aws', component: AwsComponent, canActivate: [AuthGuard] },
  //{ path: 'aws/launch', component: AwsLaunchComponent, canActivate: [AuthGuard] },
   
  // comodín
  { path: 'aws', component: AwsDashboardComponent, canActivate: [AuthGuard] },
  { path: 'aws/launch', component: AwsLaunchComponent, canActivate: [AuthGuard] },
  { path: '**', redirectTo: '/dashboard' }
];


@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
