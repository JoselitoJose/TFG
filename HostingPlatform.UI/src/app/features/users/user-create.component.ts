import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { UserService } from '../../core/user.service';

@Component({
  selector: 'app-user-create',
  templateUrl: './user-create.component.html',
  styleUrls: ['./user-create.component.css']
})
export class UserCreateComponent {
  username: string = '';
  email: string = '';
  password: string = '';
  errorMessage: string = '';
  successMessage: string = '';

  constructor(private userService: UserService, private router: Router) { }

  onCreate(): void {
    this.errorMessage = '';
    this.successMessage = '';
    // No se envía el id, el backend debe asignarlo automáticamente
    const newUser = { userName: this.username, email: this.email, password: this.password };
    this.userService.createUser(newUser).subscribe({
      next: (created) => {
        this.successMessage = 'Usuario creado correctamente.';
        setTimeout(() => {
          this.router.navigate(['/users']);
        }, 1000);
      },
      error: (err) => {
        console.error('Error al crear usuario', err);
        this.errorMessage = 'No se pudo crear el usuario. Verifica los datos.';
      }
    });
  }
}
