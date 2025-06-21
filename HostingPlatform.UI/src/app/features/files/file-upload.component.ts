// src/app/features/files/file-upload.component.ts
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { switchMap } from 'rxjs/operators';

import { AuthService } from '../../core/auth.service';
import { FileService } from '../../core/file.service';

@Component({
  selector: 'app-file-upload',
  templateUrl: './file-upload.component.html',
  styleUrls: ['./file-upload.component.css']
})
export class FileUploadComponent implements OnInit {
  uploadForm!: FormGroup;
  selectedFile: File | null = null;
  prefix = '';
  loading = false;
  error: string | null = null;

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private authService: AuthService,
    private fileService: FileService
  ) { }

  ngOnInit(): void {
    // Construir el FormGroup
    this.uploadForm = this.fb.group({
      file: [null, Validators.required]
    });
    // Leer el prefijo de la URL
    this.route.queryParams.subscribe(params => {
      this.prefix = params['prefix'] || '';
    });
  }

  // Cuando el usuario elige un fichero
  onFileChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] ?? null;
    this.uploadForm.get('file')?.setValue(this.selectedFile);
  }

  // Al enviar el formulario
  onSubmit(): void {
    if (!this.selectedFile) {
      this.error = 'Selecciona un archivo.';
      return;
    }

    this.loading = true;
    this.error = null;

    // Asegurarnos de tener el token cargado
    this.authService.loadProfile().pipe(
      switchMap(() => {
        const fd = new FormData();
        fd.append('File', this.selectedFile!, this.selectedFile!.name);
        if (this.prefix) {
          fd.append('Prefix', this.prefix);
        }
        return this.fileService.uploadFile(fd);
      })
    ).subscribe({
      next: () => {
        this.loading = false;
        // Volver al listado, manteniendo el prefix
        this.router.navigate(['/files'], { queryParams: { prefix: this.prefix } });
      },
      error: err => {
        this.loading = false;
        this.error = err.error?.message || err.message;
      }
    });
  }
}
