import { Component, OnInit, AfterViewInit, ViewChild } from '@angular/core';
import { AwsService } from '../../core/aws.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AwsInstance } from '../../models/instance.model';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatSortModule } from '@angular/material/sort';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-aws-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatButtonModule
  ],
  templateUrl: './aws-dashboard.component.html',
  styleUrls: ['./aws-dashboard.component.css']
})
export class AwsDashboardComponent implements OnInit, AfterViewInit {
  displayedColumns: string[] = ['InstanceId', 'InstanceType', 'State', 'actions'];
  dataSource = new MatTableDataSource<AwsInstance>([]);
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(
    private awsService: AwsService,
    private snackBar: MatSnackBar
  ) { }

  ngOnInit(): void {
    this.loadInstances();
  }

  ngAfterViewInit() {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  private loadInstances(): void {
    this.awsService.listInstances().subscribe({
      next: data => {
        this.dataSource.data = data.Instances || [];
      },
      error: () => {
        this.snackBar.open('Error al cargar instancias', 'Cerrar', { duration: 3000 });
      }
    });
  }

  stopInstance(id: string): void {
    if (!confirm('¿Detener esta instancia?')) return;
    this.awsService.stopInstance(id).subscribe({
      next: () => {
        this.snackBar.open('Instancia detenida', 'Cerrar', { duration: 3000 });
        this.loadInstances();
      },
      error: () => {
        this.snackBar.open('Error al detener la instancia', 'Cerrar', { duration: 3000 });
      }
    });
  }

  terminateInstance(id: string): void {
    if (!confirm('¿Terminar esta instancia?')) return;
    this.awsService.terminateInstance(id).subscribe({
      next: () => {
        this.snackBar.open('Instancia terminada', 'Cerrar', { duration: 3000 });
        this.loadInstances();
      },
      error: () => {
        this.snackBar.open('Error al terminar la instancia', 'Cerrar', { duration: 3000 });
      }
    });
  }
}
