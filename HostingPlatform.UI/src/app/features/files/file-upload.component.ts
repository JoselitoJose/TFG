import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { FileService } from '../../core/file.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from '../../core/auth.service';
import { MatIconModule } from '@angular/material/icon';





@Component({
  selector: 'app-file-upload',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule  
  ],
  templateUrl: './file-upload.component.html',
  styleUrls: ['./file-upload.component.css']
})
export class FileUploadComponent implements OnInit {
  uploadForm!: FormGroup;  // Declara sin inicializar
  selectedFile: File | null = null;

  constructor(
    private fb: FormBuilder,
    private fileService: FileService,
    private authService: AuthService,
    private snackBar: MatSnackBar
  ) { }

  ngOnInit(): void {
    this.uploadForm = this.fb.group({
      hostingId: [null],
      file: [null, Validators.required]
    });
  }

  onFileChange(event: any) {
    if (event.target.files.length > 0) {
      this.selectedFile = event.target.files[0];
      this.uploadForm.patchValue({ file: this.selectedFile });
    }
  }

  onSubmit() {
    if (this.uploadForm.invalid || !this.selectedFile) return;

    const userId = this.authService.getCurrentUserId();
    if (!userId) {
      this.snackBar.open('Error: No hay usuario logueado', 'Cerrar', { duration: 3000 });
      return;
    }

    const formData = new FormData();
    formData.append('UserId', userId.toString());
    if (this.uploadForm.get('hostingId')?.value) {
      formData.append('HostingId', this.uploadForm.get('hostingId')?.value);
    }
    formData.append('File', this.selectedFile);

    this.fileService.uploadFile(formData).subscribe({
      next: res => {
        this.snackBar.open('Archivo subido exitosamente', 'Cerrar', { duration: 3000 });
        this.uploadForm.reset();
        this.selectedFile = null;
      },
      error: err => {
        this.snackBar.open('Error al subir el archivo', 'Cerrar', { duration: 3000 });
      }
    });
  }
}
