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
import { ActivatedRoute, Router } from '@angular/router';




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
  prefix = '';

  constructor(
    private fb: FormBuilder,
    private fileService: FileService,
    private authService: AuthService,
    private snackBar: MatSnackBar,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.uploadForm = this.fb.group({});
       // aqui recibe ?prefix=... desde la URL o usa la raíz del usuario
    this.prefix = this.route.snapshot.queryParamMap.get('prefix') || '';
  }


  onFileChange(ev: Event) {
    const input = ev.target as HTMLInputElement;
    if (input.files?.length) {
      this.selectedFile = input.files[0];
    }
  }

  onSubmit() {
    if (!this.selectedFile) return;

    const formData = new FormData();
    formData.append('File', this.selectedFile);
    formData.append('UserId', this.authService.getCurrentUserId().toString());

    //  AÑADE el prefix actual:
    formData.append('Prefix', this.prefix);

    this.fileService.uploadFile(formData).subscribe({
      next: () => {
        // al volver, si quieres mantener la misma carpeta:
        this.router.navigate(['/files'], { queryParams: { prefix: this.prefix } });
      },
      error: err => alert('Error subiendo: ' + err.message)
    });
  }
}
