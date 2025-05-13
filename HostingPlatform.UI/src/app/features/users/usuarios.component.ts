// src/app/features/users/usuarios.component.ts
import { Component, OnInit, ViewChild, AfterViewInit } from '@angular/core';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';

export interface Usuario {
  nombre: string;
  email: string;
  rol: string;
}

const USUARIOS_DATA: Usuario[] = [
  { nombre: 'Juan Pérez', email: 'juan@ejemplo.com', rol: 'Admin' },
  { nombre: 'Ana Gómez', email: 'ana@ejemplo.com', rol: 'Usuario' },
  { nombre: 'Luis Torres', email: 'luis@ejemplo.com', rol: 'Usuario' },
  // ... más usuarios de ejemplo
];

@Component({
  selector: 'app-usuarios',
  templateUrl: './usuarios.component.html',
  styleUrls: ['./usuarios.component.css']
})
export class UsuariosComponent implements OnInit, AfterViewInit {
  displayedColumns: string[] = ['nombre', 'email', 'rol', 'acciones'];
  dataSource = new MatTableDataSource<Usuario>(USUARIOS_DATA);

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  ngOnInit(): void { }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  editUser(user: Usuario): void {
    console.log('Editar', user);
    // Aquí iría tu lógica de abrir un diálogo o ruta de edición
  }

  deleteUser(user: Usuario): void {
    console.log('Eliminar', user);
    // Aquí tu lógica de confirmación y llamada al servicio
  }
}
