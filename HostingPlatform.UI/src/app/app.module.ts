import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import {
  HttpClientModule,
  HTTP_INTERCEPTORS
} from '@angular/common/http';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';

// Core
import { AuthService } from './core/auth.service';
import { TokenInterceptor } from './core/token-interceptor.service';
import { AuthGuard } from './core/auth.guard';

// Material
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

// Features
import { LoginComponent } from './features/auth/login.component';
import { RegisterComponent } from './features/auth/register.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { UserListComponent } from './features/users/user-list.component';
import { UserCreateComponent } from './features/users/user-create.component';
import { FileUploadComponent } from './features/files/file-upload.component';
import { FileListComponent } from './features/files/file-list.component';
import { AwsDashboardComponent } from './features/aws/aws-dashboard.component';
import { AwsLaunchComponent } from './features/aws/aws-launch.component';

@NgModule({
  declarations: [
            
    AppComponent // SOLO componentes NO‑stand‑alone
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    BrowserAnimationsModule,
    FormsModule,
    ReactiveFormsModule,

    // Material
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatSnackBarModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,

    //  Aquí los stand‑alone
    LoginComponent,
    RegisterComponent,
    DashboardComponent,
    UserListComponent,
    UserCreateComponent,
    FileUploadComponent,
    FileListComponent,
    AwsDashboardComponent,
    AwsLaunchComponent
  ],
  providers: [
    AuthService,
    AuthGuard,
    { provide: HTTP_INTERCEPTORS, useClass: TokenInterceptor, multi: true }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
