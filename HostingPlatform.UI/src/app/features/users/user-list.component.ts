import { Component, OnInit } from '@angular/core';
import { UserService } from '../../core/user.service';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-user-list',
  templateUrl: './user-list.component.html',
  styleUrls: ['./user-list.component.css']
})
export class UserListComponent implements OnInit {
  users: User[] = [];
  loading = true;
  errorMessage = '';

  constructor(private userService: UserService) { }

  ngOnInit(): void {
    this.userService.getAllUsers().subscribe(
      (users: User[]) => {
        this.users = users;
        this.loading = false;
      },
      err => {
        console.error('Error obteniendo usuarios', err);
        this.errorMessage = 'No se pudo obtener la lista de usuarios.';
        this.loading = false;
      }
    );
  }
}
