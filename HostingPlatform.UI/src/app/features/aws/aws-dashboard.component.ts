import { Component, OnInit } from '@angular/core';
import { AwsService } from '../../core/aws.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AwsInstance } from '../../models/instance.model';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-aws-dashboard',
  standalone: true,
  imports: [
    CommonModule, // Necesario para *ngFor y pipes (como date)
    MatCardModule // Para <mat-card>, <mat-card-title> y <mat-card-content>
  ],
  templateUrl: './aws-dashboard.component.html',
  styleUrls: ['./aws-dashboard.component.css']
})
export class AwsDashboardComponent implements OnInit {
  instances: AwsInstance[] = [];

  constructor(private awsService: AwsService,
    private snackBar: MatSnackBar) { }

  ngOnInit(): void {
    this.loadInstances();
  }

  loadInstances() {
    this.awsService.listInstances().subscribe((data: any) => {
      this.instances = data.Instances || [];
    }, err => {
      this.snackBar.open('Error al cargar instancias', 'Cerrar', { duration: 3000 });
    });
  }

  stopInstance(instanceId: string) {
    if (confirm('¿Estás seguro de detener esta instancia?')) {
      this.awsService.stopInstance(instanceId).subscribe(() => {
        this.snackBar.open('Instancia detenida', 'Cerrar', { duration: 3000 });
        this.loadInstances();
      }, err => {
        this.snackBar.open('Error al detener la instancia', 'Cerrar', { duration: 3000 });
      });
    }
  }

  terminateInstance(instanceId: string) {
    if (confirm('¿Estás seguro de terminar esta instancia? Esta acción es irreversible.')) {
      this.awsService.terminateInstance(instanceId).subscribe(() => {
        this.snackBar.open('Instancia terminada', 'Cerrar', { duration: 3000 });
        this.loadInstances();
      }, err => {
        this.snackBar.open('Error al terminar la instancia', 'Cerrar', { duration: 3000 });
      });
    }
  }
}
