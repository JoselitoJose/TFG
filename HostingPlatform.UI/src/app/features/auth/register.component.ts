// src/app/features/auth/register.component.ts
import { Component } from '@angular/core';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  username = '';
  email = '';
  password = '';
  errorMessage = '';
  successMessage = '';

  constructor(private authService: AuthService) { }

  onRegister() {
    // obligamos a minúsculas en el front
    //this.username = this.username.toLowerCase();
    // redirigimos al Hosted UI de Cognito
    this.authService.register();
  }
}
