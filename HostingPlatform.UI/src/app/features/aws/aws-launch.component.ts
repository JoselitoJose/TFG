import { Component } from '@angular/core';
import { AwsService } from '../../core/aws.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-aws-launch',
  standalone: true,
  imports: [
    CommonModule,  // Para *ngIf, *ngFor, pipes, etc.
    MatCardModule  // Para <mat-card>, <mat-card-title> y <mat-card-content>
  ],
  templateUrl: './aws-launch.component.html',
  styleUrls: ['./aws-launch.component.css']
})
export class AwsLaunchComponent {
  launching = false;

  constructor(private awsService: AwsService,
    private snackBar: MatSnackBar,
    private router: Router) { }

  launchInstance() {
    this.launching = true;
    this.awsService.launchInstance().subscribe({
      next: res => {
        this.snackBar.open('Instancia lanzada exitosamente', 'Cerrar', { duration: 3000 });
        this.router.navigate(['/aws']);
      },
      error: err => {
        this.snackBar.open('Error al lanzar instancia', 'Cerrar', { duration: 3000 });
        this.launching = false;
      }
    });
  }
}
