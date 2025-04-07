import { Component, OnInit } from '@angular/core';
import { FileService } from '../../core/file.service';
import { UserFile } from '../../models/file.model';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';

import { AuthService } from '../../core/auth.service';




@Component({
  selector: 'app-file-list',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule
  ],
  templateUrl: './file-list.component.html',
  styleUrls: ['./file-list.component.css']
})


export class FileListComponent implements OnInit {
  files: UserFile[] = [];
  userId!: number; // Se obtiene dinámicamente

  constructor(
    private fileService: FileService,
    private authService: AuthService,
    private snackBar: MatSnackBar
  ) { }

  ngOnInit(): void {
    this.userId = this.authService.getCurrentUserId();
    this.loadFiles();
  }

  loadFiles() {
    this.fileService.listFiles(this.userId).subscribe({
      next: files => this.files = files,
      error: err => {
        this.snackBar.open('Error al cargar archivos', 'Cerrar', { duration: 3000 });
      }
    });
  }

  deleteFile(fileId: number) {
    if (confirm('¿Estás seguro de eliminar este archivo?')) {
      this.fileService.deleteFile(fileId).subscribe({
        next: () => {
          this.snackBar.open('Archivo eliminado', 'Cerrar', { duration: 3000 });
          this.loadFiles();
        },
        error: err => {
          this.snackBar.open('Error al eliminar archivo', 'Cerrar', { duration: 3000 });
        }
      });
    }
  }
}
