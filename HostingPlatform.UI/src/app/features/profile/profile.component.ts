import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
  FormsModule
} from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar } from '@angular/material/snack-bar';

import { AuthService } from '../../core/auth.service';
import { FileService } from '../../core/file.service';
import { ProfileResponse, UpdateProfileRequest } from '../../models/profile.model';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-profile',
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
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.css']
})
export class ProfileComponent implements OnInit {
  profileForm!: FormGroup;
  user!: User;
  fileCount = 0;

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private fileService: FileService,
    private snackBar: MatSnackBar
  ) { }

  ngOnInit(): void {
    this.profileForm = this.fb.group({
      userName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      firstName: [''],
      lastName: ['']
    });

    // Cargar perfil
    this.auth.getProfile().subscribe({
      next: (p: ProfileResponse) => {
        // Mapear a nuestro modelo User
        this.user = {
          id: p.userId,
          userName: p.userName,
          email: p.email,
          firstName: p.firstName,
          lastName: p.lastName,
          s3Prefix: p.s3Prefix
        };
        // Parchar formulario
        this.profileForm.patchValue({
          userName: p.userName,
          email: p.email,
          firstName: p.firstName,
          lastName: p.lastName
        });
        // Contar archivos del usuario
        this.fileService.listFiles(p.userId).subscribe(files => {
          this.fileCount = files.length;
        });
      },
      error: err => {
        console.error('Error cargando perfil', err);
        this.snackBar.open('No se pudo cargar el perfil', 'Cerrar', { duration: 3000 });
      }
    });
  }

  onSubmit(): void {
    if (this.profileForm.invalid) return;

    const update: UpdateProfileRequest = {
      userName: this.profileForm.value.userName,
      email: this.profileForm.value.email,
      firstName: this.profileForm.value.firstName,
      lastName: this.profileForm.value.lastName
    };

    this.auth.updateProfile(update).subscribe({
      next: () => {
        this.snackBar.open('Perfil actualizado correctamente', 'Cerrar', { duration: 3000 });
      },
      error: err => {
        console.error('Error actualizando perfil', err);
        this.snackBar.open('Error al actualizar el perfil', 'Cerrar', { duration: 3000 });
      }
    });
  }
}
