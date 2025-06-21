// src/app/features/profile/profile.component.ts
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-profile',
  templateUrl: './profile.component.html'
})
export class ProfileComponent implements OnInit {
  profileForm!: FormGroup;
  userName = '';
  email = '';

  constructor(
    private fb: FormBuilder,
    private auth: AuthService
  ) { }

  ngOnInit(): void {
    this.profileForm = this.fb.group({
      userName: [''],
      email: ['']
    });

    this.auth.getProfile().subscribe({
      next: p => {
        this.userName = p.userName;
        this.email = p.email;
        this.profileForm.patchValue(p);
      },
      error: err => console.error('No logged in', err)
    });
  }

  onSubmit(): void {
    // opcional: llamar a un PUT /api/Auth/profile si lo tienes
  }
}
