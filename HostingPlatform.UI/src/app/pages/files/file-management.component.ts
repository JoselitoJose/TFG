import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { FileService } from '../../core/file.service';


@Component({
  selector: 'app-file-management',
  templateUrl: './file-management.component.html',
  styleUrls: ['./file-management.component.scss']
})
export class FileManagementComponent implements OnInit {
  files: any[] = [];
  displayedColumns = ['fileName', 'uploadDate', 'actions'];

  @ViewChild('fileInput') fileInput!: ElementRef;

  constructor(private fileService: FileService) {}

  ngOnInit() {
    this.fileService.getFiles().subscribe(files => this.files = files);
  }

  loadFiles() {
    const userId = 1; // o dinámico desde authService
    this.fileService.listFiles(userId).subscribe(data => this.files = data);
  }

  onFileSelected(event: any) {
    const file: File = event.target.files[0];
    if (file) {
      const form = new FormData();
      form.append('UserId', '1'); // o dinámico
      form.append('File', file);
      this.fileService.uploadFile(form).subscribe(() => this.loadFiles());
    }
  }

  deleteFile(id: number) {
    this.fileService.deleteFile(id).subscribe(() => this.loadFiles());
  }
}
