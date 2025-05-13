// src/app/app.module.ts
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';

// Core
import { AuthService } from './core/auth.service';
import { AuthGuard } from './core/auth.guard';
import { TokenInterceptor } from './core/token-interceptor.service';

// Layout (no-standalone)
import { NavComponent } from './layout/nav/nav.component';

// Non-standalone (ahora sin standalone: true)
import { DashboardComponent } from './features/dashboard/dashboard.component';

// Standalone feature components
import { LoginComponent } from './features/auth/login.component';
import { RegisterComponent } from './features/auth/register.component';
import { UserListComponent } from './features/users/user-list.component';
import { UserCreateComponent } from './features/users/user-create.component';
import { FileListComponent } from './features/files/file-list.component';
import { FileUploadComponent } from './features/files/file-upload.component';
import { AwsDashboardComponent } from './features/aws/aws-dashboard.component';
import { AwsLaunchComponent } from './features/aws/aws-launch.component';
import { ArchivosComponent } from './features/files/archivos.component';
import { AwsComponent } from './features/aws/aws.component';





// Angular Material
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatMenuModule } from '@angular/material/menu';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatSortModule } from '@angular/material/sort';


// Charts
import { NgChartsConfiguration, NgChartsModule } from 'ng2-charts';
import { UsuariosComponent } from './features/users/usuarios.component';

@NgModule({
  declarations: [
    // Sólo los NO-standalone
    AppComponent,
    NavComponent,
    DashboardComponent,
    UsuariosComponent,
    AwsComponent,
    ArchivosComponent
  ],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    HttpClientModule,
    FormsModule,
    ReactiveFormsModule,
    AppRoutingModule,

    // Angular Material
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatSidenavModule,
    MatListModule,
    MatMenuModule,
    MatSnackBarModule,
    MatGridListModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
      // Tabla, paginación y orden
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,

    // Charts
    NgChartsModule,

    // Standalone feature components
    LoginComponent,
    RegisterComponent,
    UserListComponent,
    UserCreateComponent,
    FileListComponent,
    FileUploadComponent,
    AwsDashboardComponent,
    AwsLaunchComponent

  ],
  providers: [
    AuthService,
    AuthGuard,
    { provide: HTTP_INTERCEPTORS, useClass: TokenInterceptor, multi: true },
    { provide: NgChartsConfiguration, useValue: { generateColors: true } }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
