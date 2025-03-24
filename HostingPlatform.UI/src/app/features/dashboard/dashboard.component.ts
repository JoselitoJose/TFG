import { Component, OnInit } from '@angular/core';
import { UserService } from '../../core/user.service';
import { AwsService } from '../../core/aws.service';
import { FileService } from '../../core/file.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule
  ],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  userCount: number = 0;
  fileCount: number = 0;
  instances: any[] = [];

  constructor(private userService: UserService,
    private fileService: FileService,
    private awsService: AwsService,
    private snackBar: MatSnackBar) { }

  ngOnInit(): void {
    this.loadUsers();
    this.loadFiles();
    this.loadInstances();
  }

  loadUsers() {
    this.userService.getAllUsers().subscribe(users => {
      this.userCount = users.length;
    }, err => {
      this.snackBar.open('Error al cargar usuarios', 'Cerrar', { duration: 3000 });
    });
  }

  loadFiles() {
    // Suponiendo userId = 1 para demo
    this.fileService.listFiles(1).subscribe(files => {
      this.fileCount = files.length;
    }, err => {
      this.snackBar.open('Error al cargar archivos', 'Cerrar', { duration: 3000 });
    });
  }

  loadInstances() {
    this.awsService.listInstances().subscribe((data: any) => {
      this.instances = data.Instances || [];
    }, err => {
      this.snackBar.open('Error al cargar instancias AWS', 'Cerrar', { duration: 3000 });
    });
  }
}
