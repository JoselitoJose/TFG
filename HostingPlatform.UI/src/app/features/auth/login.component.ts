// src/app/features/auth/login.component.ts
import { Component } from '@angular/core';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html'
})
export class LoginComponent {
  constructor(public auth: AuthService) { }

  login(): void {
    this.auth.login();
  }
}
