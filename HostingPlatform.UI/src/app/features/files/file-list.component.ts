import { Component, OnInit } from '@angular/core';
import { FileService } from '../../core/file.service';
import { AuthService } from '../../core/auth.service';

interface UserFile {
  id: number;
  fileName?: string;
  // ...otros campos del archivo (tamaño, fecha, etc. si los añado mas adelante)
}

@Component({
  selector: 'app-file-list',
  templateUrl: './file-list.component.html',
  styleUrls: ['./file-list.component.css']
})
export class FileListComponent implements OnInit {
  files: UserFile[] = [];
  loading: boolean = true;
  errorMessage: string = '';

  constructor(private fileService: FileService, private authService: AuthService) { }

  ngOnInit(): void {
    this.fetchFiles();
  }

  fetchFiles(): void {
    this.loading = true;
    this.errorMessage = '';
    const userId = this.authService.getCurrentUserId();
    this.fileService.listFiles(userId).subscribe({
      next: (files: UserFile[]) => {
        this.files = files;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error cargando archivos', err);
        this.errorMessage = 'No se pudieron cargar los archivos.';
        this.loading = false;
      }
    });
  }

  deleteFile(fileId: number): void {
    if (!confirm('¿Seguro que deseas eliminar este archivo?')) {
      return;
    }
    this.fileService.deleteFile(fileId).subscribe({
      next: () => {
        // Actualizar lista local filtrando el eliminado
        this.files = this.files.filter(f => f.id !== fileId);
      },
      error: (err) => {
        console.error('Error eliminando archivo', err);
        alert('No se pudo eliminar el archivo. Inténtalo de nuevo.');
      }
    });
  }
}
