import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { FileService } from '../../core/file.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';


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
    MatButtonModule
  ],
  templateUrl: './file-upload.component.html',
  styleUrls: ['./file-upload.component.css']
})
export class FileUploadComponent {
  uploadForm: FormGroup;
  selectedFile: File | null = null;

  constructor(private fb: FormBuilder,
    private fileService: FileService,
    private snackBar: MatSnackBar) {
    this.uploadForm = this.fb.group({
        userId: [1, Validators.required],  // Para pruebas, se usa userId = 1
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

    const formData = new FormData();
    // dEBO TENER CUIDADO CON LOS NOMBRES DE REFERENCIA, QUE DEBEN ESCRIBIRSE IGUAL
    formData.append('Bucket', 'mi-proyecto-hosting-bucket'); // Valor fijo que usas en el backend
    formData.append('FileName', this.selectedFile.name);       // Usa el nombre original del archivo
    formData.append('UserId', this.uploadForm.get('userId')?.value);
    if (this.uploadForm.get('HostingId')?.value) {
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
