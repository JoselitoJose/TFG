// src/app/features/profile/profile.component.ts
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AuthService } from '../../core/auth.service';
import { ProfileResponse } from '../../models/profile.model';

@Component({
  selector: 'app-profile',
  templateUrl: './profile.component.html'
})


export class ProfileComponent implements OnInit {
  user!: { userName: string; email: string };
  isAdmin = false;
  fileCount = 0;
  totalSize = 0;         // bytes
  subdomain = '';
  registrationDate!: Date;

  userName = '';
  email = '';

  /* UI state */
  saving = false;
  profileForm!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private auth: AuthService
  ) { }

  ngOnInit(): void {

    /* 1. cargamos perfil */
    this.auth.loadProfile().subscribe(p => {
      this.user = { userName: p.userName, email: p.email };
      this.isAdmin = p.isAdmin;
      this.subdomain = `${p.userName.toLowerCase()}.hostingtfg.me`;
      this.registrationDate = new Date();            // o p.registeredAt
    });

    /* 2. stats muy básicas (pon lo que ya tengas)  */
    this.fileCount = 0;
    this.totalSize = 0;

    /* 3. reactive form */
    this.profileForm = this.fb.group({
      userName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]]
    });
  }


  onSubmit(): void {
    if (this.profileForm.invalid) { return; }

    this.saving = true;
    // aquí llamarías a tu servicio de actualización → this.auth.updateProfile(...)
    setTimeout(() => { this.saving = false; }, 800);   // stub visual
  }


  onDeleteAccount() {
    if (!confirm('¿Seguro que quieres eliminar tu cuenta? Esta acción es irreversible.')) {
      return;
    }

    this.auth.deleteAccount().subscribe({
      next: () => {
        // uso el logout que ya limpia cookies y estado
        this.auth.logout();
      },
      error: err => {
        console.error('Error eliminando cuenta', err);
        alert('No se pudo eliminar la cuenta. Inténtalo de nuevo.');
      }
    });
  }
}
