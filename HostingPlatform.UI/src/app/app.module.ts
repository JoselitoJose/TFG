// src/app/app.module.ts
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';

import { CredentialsInterceptor } from './core/credentials.interceptor';

// Routing
import { AppRoutingModule } from './app-routing.module';

// Root component & layout
import { AppComponent } from './app.component';
//import { NavComponent } from './layout/nav/nav.component';

// Services & guards
import { AuthService } from './core/auth.service';
import { AuthGuard } from './core/auth.guard';
import { AdminGuard } from './core/admin.guard';
//import { TokenInterceptor } from './core/token-interceptor.service';
import { FolderDepthPipe } from './core/folder-depth.pipe'; 

// Angular Material (opcional, si en tu proyecto lo usas)
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatTableModule } from '@angular/material/table';
import { MatSortModule } from '@angular/material/sort';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

// ng2-charts
import { NgChartsModule, NgChartsConfiguration } from 'ng2-charts';

// Bootstrap / Paper Dashboard (si usas ng-bootstrap)
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';

// Feature components
import { LoginComponent } from './features/auth/login.component';
import { RegisterComponent } from './features/auth/register.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { FileListComponent } from './features/files/file-list.component';
import { FileUploadComponent } from './features/files/file-upload.component';
import { AwsDashboardComponent } from './features/aws/aws-dashboard.component';
import { AwsLaunchComponent } from './features/aws/aws-launch.component';
import { AwsService } from './core/aws.service';
import { UserListComponent } from './features/users/user-list.component';
import { UserCreateComponent } from './features/users/user-create.component';
//import { NavbarComponent } from './layout/navbar/navbar.component';
import { SidebarComponent } from './layout/mainPanel/mainPanel.component';
//import { FooterComponent } from './layout/footer/footer.component';
import { AdminDashboardComponent } from './features/admin/admin.component';
import { ProfileComponent } from './features/profile/profile.component';
import { FilesizePipe } from './core/filesize.pipe';
import { RouterModule } from '@angular/router';
import { WelcomeComponent } from './features/welcome/welcome.component';




@NgModule({
  declarations: [
    AppComponent,
    WelcomeComponent,
    AdminDashboardComponent, 
    //NavComponent,
    LoginComponent,
    RegisterComponent,
    DashboardComponent,
    FileListComponent,
    AwsDashboardComponent,
    AwsLaunchComponent,
    SidebarComponent,
    UserListComponent,
    FolderDepthPipe, 
    UserCreateComponent,
    ProfileComponent,
    FilesizePipe,
    FileUploadComponent,
    WelcomeComponent,
  ],
  imports: [
    RouterModule,
    BrowserModule,
    BrowserAnimationsModule,
    HttpClientModule,
    FormsModule,
    ReactiveFormsModule,
    AppRoutingModule,
    MatSnackBarModule,
    NgChartsModule,
    NgbModule,

    /* Material */
    MatToolbarModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatGridListModule,
    MatTableModule,
    MatSortModule,
    MatPaginatorModule,
    MatFormFieldModule,
    MatInputModule,
  
  ],
  providers: [
    AuthService,
    AuthGuard,
    AdminGuard,
    //{ provide: HTTP_INTERCEPTORS, useClass: TokenInterceptor, multi: true },
    { provide: HTTP_INTERCEPTORS, useClass: CredentialsInterceptor, multi: true },
    // configuración de ng2-charts (colores automáticos)
    { provide: NgChartsConfiguration, useValue: { generateColors: true } }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
