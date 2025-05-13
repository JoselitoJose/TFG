import { Component, OnInit, ViewChild } from '@angular/core';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { FileService } from '../../core/file.service';
import { AuthService } from '../../core/auth.service';
import { UserFile } from '../../models/file.model';

@Component({
  selector: 'app-archivos',
  templateUrl: './archivos.component.html',
  styleUrls: ['./archivos.component.css']
})
export class ArchivosComponent implements OnInit {
  displayedColumns = ['id', 'fileName', 'uploadDate', 'acciones'];
  dataSource = new MatTableDataSource<UserFile>([]);
  selectedFile?: File;
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(
    private fileService: FileService,
    private authService: AuthService
  ) { }

  ngOnInit(): void {
    this.loadFiles();
  }

  ngAfterViewInit() {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  private loadFiles(): void {
    const userId = this.authService.getCurrentUserId();
    if (!userId) return;
    this.fileService.listFiles(userId).subscribe({
      next: files => this.dataSource.data = files,
      error: _ => alert('Error al cargar archivos')
    });
  }

  onFileChange(event: any): void {
    if (event.target.files.length) {
      this.selectedFile = event.target.files[0];
    }
  }

  upload(): void {
    const userId = this.authService.getCurrentUserId();
    if (!userId || !this.selectedFile) return;
    const fd = new FormData();
    fd.append('UserId', userId.toString());
    fd.append('File', this.selectedFile);
    this.fileService.uploadFile(fd).subscribe({
      next: () => {
        this.selectedFile = undefined;
        this.loadFiles();
      },
      error: _ => alert('Error al subir archivo')
    });
  }

  delete(id: number): void {
    if (!confirm('¿Eliminar este archivo?')) return;
    this.fileService.deleteFile(id).subscribe({
      next: () => this.loadFiles(),
      error: _ => alert('Error al eliminar archivo')
    });
  }

  download(file: UserFile): void {
    if (file.s3Url) {
      window.open(file.s3Url, '_blank');
    } else {
      alert('Archivo sin URL de descarga');
    }
  }
}
