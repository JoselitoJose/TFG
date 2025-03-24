import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AuthService } from '../../core/auth.service';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';

import { CommonModule } from '@angular/common'; // Provee *ngIf, *ngFor, pipes, etc.
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';



@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  loginForm: FormGroup;
  loading = false;

  constructor(private fb: FormBuilder, private authService: AuthService,
    private router: Router, private snackBar: MatSnackBar) {
    this.loginForm = this.fb.group({
      EmailOrUserName: ['', Validators.required],
      Password: ['', Validators.required]
    });

  }
  
  onSubmit() {
    if (this.loginForm.invalid) return;

    this.loading = true;
    this.authService.login(this.loginForm.value).subscribe({
      next: () => {
        this.snackBar.open('Login exitoso', 'Cerrar', { duration: 3000 });
        this.router.navigate(['/dashboard']);
      },
      error: err => {
        this.snackBar.open('Error en login: ' + (err.error?.message || 'Error desconocido'), 'Cerrar', { duration: 3000 });
        this.loading = false;
      }
    });
  }
}
