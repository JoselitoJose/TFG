import { Component, OnInit } from '@angular/core';
import { FileService } from '../../core/file.service';
import { UserFile } from '../../models/file.model';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';


@Component({
  selector: 'app-file-list',
  standalone: true,
  imports: [
    CommonModule, // Provee *ngFor y el pipe date
    MatCardModule // Para <mat-card>, <mat-card-title>, <mat-card-content>
  ],
  templateUrl: './file-list.component.html',
  styleUrls: ['./file-list.component.css']
})
export class FileListComponent implements OnInit {
  files: UserFile[] = [];
  userId = 1; // Para demo, se asume userId = 1

  constructor(private fileService: FileService,
    private snackBar: MatSnackBar) { }

  ngOnInit(): void {
    this.loadFiles();
  }

  loadFiles() {
    this.fileService.listFiles(this.userId).subscribe(files => {
      this.files = files;
    }, err => {
      this.snackBar.open('Error al cargar archivos', 'Cerrar', { duration: 3000 });
    });
  }

  deleteFile(fileId: number) {
    if (confirm('¿Estás seguro de eliminar este archivo?')) {
      this.fileService.deleteFile(fileId).subscribe(() => {
        this.snackBar.open('Archivo eliminado', 'Cerrar', { duration: 3000 });
        this.loadFiles();
      }, err => {
        this.snackBar.open('Error al eliminar archivo', 'Cerrar', { duration: 3000 });
      });
    }
  }
}
