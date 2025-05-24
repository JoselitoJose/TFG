import { Component, OnInit } from '@angular/core';
import { FileService } from '../../core/file.service';
import { AuthService } from '../../core/auth.service';

import { UserFile } from '../../models/file.model';

/*
interface UserFile {
  id: number;
  fileName?: string;
  // ...otros campos del archivo (tamaño, fecha, etc. si los añado mas adelante)
}
*/

@Component({
  selector: 'app-file-list',
  templateUrl: './file-list.component.html',
  styleUrls: ['./file-list.component.css']
})
export class FileListComponent implements OnInit {
  files: UserFile[] = [];
  loading: boolean = false;
  errorMessage: string = '';
  currentPrefix = '';        // carpeta raíz

  constructor(private fileService: FileService, private authService: AuthService) { }

  ngOnInit(): void {
    // 1) Saca el prefijo de S3 del usuario
    const s3p = this.authService.getS3Prefix();
    this.currentPrefix = s3p ? `${s3p}/` : '';
    // 2) Carga raíz
    this.loadFiles();

   // this.fetchFiles();
  }
  
  // ID del usuario logueado
  private get userId(): number {
    return this.authService.getCurrentUserId();
  }

  loadFiles(): void {
    this.loading = true;
    this.errorMessage = '';
    this.fileService.listFiles(this.userId, this.currentPrefix)
      .subscribe({
        next: files => {
          this.files = files;
          this.loading = false;
        },
        error: err => {
          this.errorMessage = 'Error cargando archivos';
          this.loading = false;
        }
      });
  }

  // Si es carpeta (fileKey termina en "/"), entonces entra en ella
  enterFolder(f: UserFile): void {
    if (!f.fileKey.endsWith('/')) return;
    this.currentPrefix = f.fileKey;
    this.loadFiles();
  }

  // Subir un nivel o volver atras
  up(): void {
    if (!this.currentPrefix) return;
    const parts = this.currentPrefix.split('/').filter(p => p);
    parts.pop();
    const s3p = this.authService.getS3Prefix();
    this.currentPrefix = parts.length
      ? parts.join('/') + '/'
      : (s3p ? `${s3p}/` : '');
    this.loadFiles();
  }

  /*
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
  }*/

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

  createFolder(): void {
    const name = prompt('Nombre de la nueva carpeta:');
    if (!name) return;
    this.fileService.createFolder(this.userId, name)
      .subscribe({
        next: () => this.loadFiles(),
        error: (err: any) => alert('Error: ' + (err.error?.message || err.message))
      });
  }

  renameOrMove(file: UserFile): void {
    const nk = prompt('Nueva ruta/clave completa:', file. fileKey);
    if (!nk) return;
    this.fileService.moveFile(file.id, nk)
      .subscribe({
        next: () => this.loadFiles(),
        error: (err: any) => alert('Error: ' + (err.error?.message || err.message))
      });
  }

}
