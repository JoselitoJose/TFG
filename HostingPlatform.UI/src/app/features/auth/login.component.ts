import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  // Credenciales vinculadas al formulario
  emailOrUser: string = '';
  password: string = '';
  errorMessage: string = '';

  constructor(private authService: AuthService, private router: Router) { }

  /*
  onLogin(): void {
    // Reinicia mensaje de error
    this.errorMessage = '';
    const credentials = { EmailOrUserName: this.emailOrUser, Password: this.password };
    this.authService.login(credentials).subscribe({
      next: () => {
        // Login exitoso -> navegar al dashboard
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        // Error en login -> mostrar mensaje
        console.error('Error en inicio de sesión', err);
        this.errorMessage = 'Credenciales inválidas. Por favor, inténtalo de nuevo.';
      }
    });
  }
  */
  onSubmit() {
    const credentials = { EmailOrUserName: this.emailOrUser, Password: this.password };
    this.authService.login(credentials).subscribe({
      next: (res) => {
        if (res.isAdmin) {
          this.router.navigate(['/admin']);
        } else {
          this.router.navigate(['/dashboard']);
        }
      },
      error: err => {
        console.error('Error en inicio de sesión', err);
        this.errorMessage = 'Credenciales inválidas. Por favor, inténtalo de nuevo.'; }
    });
  }
}


