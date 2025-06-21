// src/app/features/files/file-list.component.ts
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { tap, switchMap, map } from 'rxjs/operators';

import { FileService } from '../../core/file.service';
import { AuthService } from '../../core/auth.service';
import { UserFile } from '../../models/file.model';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-file-list',
  templateUrl: './file-list.component.html',
  styleUrls: ['./file-list.component.css']
})
export class FileListComponent implements OnInit {
  files: UserFile[] = [];
  loading = false;
  errorMessage = '';

  /** Prefijo actual dentro del bucket (termina siempre en “/” o vacío). */
  currentPrefix = '';
  /** Prefijo que llega a través del query-string (sin normalizar). */
  prefix = '';

  /** URL pública construida a partir del prefijo (`https://{prefix}.{domain}/`). */
  siteUrl = '';

  constructor(
    private fileService: FileService,
    public authService: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    /* 1) Cargamos perfil → ya tenemos s3Prefix y cookie válida.
       2) Leemos ‘prefix’ de la URL.
       3) Listamos archivos sólo con el prefijo (el back deduce el usuario desde la cookie). */
    this.authService.loadProfile().pipe(
      tap(() => this.loading = true),

      // leemos ?prefix=…
      switchMap(() => this.route.queryParams.pipe(
        map(p => p['prefix'] || '')
      )),

      tap(prefixFromUrl => {
        this.prefix = prefixFromUrl;

        // si no hay ?prefix, arrancamos en la raíz del usuario
        const s3p = this.authService.getCurrentS3Prefix();
        this.currentPrefix = prefixFromUrl
          ? prefixFromUrl.replace(/\/$/, '') + '/'
          : `${s3p}/`;

        this.buildSiteUrl();
      }),

      // llamada final a listFiles (sin userId)
      switchMap(() => this.fileService.listFiles(this.currentPrefix))
    ).subscribe({
      next: files => {
        this.files = files;
        this.loading = false;
      },
      error: err => {
        console.error('Error cargando archivos', err);
        this.errorMessage = err.error?.message || 'Error cargando archivos';
        this.loading = false;
        if (err.status === 401) this.router.navigate(['/login']);
      }
    });
  }

  /** Reconstruye la URL pública del sitio estático basado en el prefijo. */
  private buildSiteUrl(): void {
    const up = this.currentPrefix.replace(/\/$/, '');
    this.siteUrl = up ? `https://${up}.${environment.domain}/` : '';
  }

  /** Recarga la lista de archivos para el `currentPrefix`. */
  private loadFiles(): void {
    this.loading = true;
    this.errorMessage = '';
    this.fileService.listFiles(this.currentPrefix).subscribe({
      next: f => { this.files = f; this.loading = false; },
      error: e => {
        console.error('Error listando archivos', e);
        this.errorMessage = e.error?.message || 'Error listando archivos';
        this.loading = false;
      }
    });
  }

  /** Entra en una subcarpeta cambiando la query `prefix`. */
  enterFolder(f: UserFile): void {
    if (!f.fileKey?.endsWith('/')) return;
    this.router.navigate([], {
      queryParams: { prefix: f.fileKey },
      queryParamsHandling: 'merge'
    });
  }

  /** Sube un nivel en la jerarquía. */
  up(): void {
    const parts = this.currentPrefix.split('/').filter(p => p);
    parts.pop();
    const newPref = parts.length ? parts.join('/') + '/' : '';
    this.router.navigate([], {
      queryParams: { prefix: newPref || null },
      queryParamsHandling: 'merge'
    });
  }

  deleteFile(id: number): void {
    if (!confirm('¿Seguro que deseas eliminar este archivo?')) return;
    this.fileService.deleteFile(id).subscribe({
      next: () => this.files = this.files.filter(f => f.id !== id),
      error: e => alert('No se pudo eliminar el archivo.')
    });
  }


  // ID del usuario logueado
  private get userId(): number {
    return this.authService.getCurrentUserId();
  }

  /** Crea una carpeta en el nivel actual */
  createFolder(): void {
    const name = prompt('Nombre de la nueva carpeta:');
    if (!name) { return; }
    this.fileService.createFolder(name, this.currentPrefix)
      .subscribe({ next: () => this.loadFiles() });
  }

  /** Crea una sub-carpeta dentro de `parentKey` (botón + en cada fila) */
  createFolderIn(parent: string): void {
    const name = prompt('Nombre de la nueva carpeta:');
    if (!name) { return; }
    this.fileService.createFolder(name, parent)
      .subscribe({ next: () => this.loadFiles() });
  }

  renameOrMove(f: UserFile): void {
    const nk = prompt('Nueva ruta/clave completa:', f.fileKey);
    if (!nk) return;
    this.fileService.moveFile(f.id!, nk).subscribe({
      next: () => this.loadFiles(),
      error: e => alert('Error: ' + (e.error?.message || e.message))
    });
  }

  visitSite(): void {
    if (this.siteUrl) window.open(this.siteUrl, '_blank');
  }
}
