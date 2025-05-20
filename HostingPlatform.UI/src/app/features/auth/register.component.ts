import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent {
  username: string = '';
  email: string = '';
  password: string = '';
  errorMessage: string = '';
  successMessage: string = '';

  constructor(private authService: AuthService, private router: Router) { }

  onRegister(): void {
    this.errorMessage = '';
    this.successMessage = '';
    const data = { username: this.username, email: this.email, password: this.password };
    this.authService.register(data).subscribe({
      next: () => {
        // Registro exitoso -> mostrar mensaje y redirigir a login
        this.successMessage = 'Registro completado con éxito. Ahora puedes iniciar sesión.';
        // Espera un momento y navega al login
        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 1500);
      },
      error: (err) => {
        console.error('Error en registro', err);
        this.errorMessage = 'No se pudo completar el registro. Verifica los datos e inténtalo de nuevo.';
      }
    });
  }
}
