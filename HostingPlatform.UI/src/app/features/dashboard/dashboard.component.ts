// src/app/features/dashboard/dashboard.component.ts
import { Component, OnInit } from '@angular/core';
import { trigger, transition, style, animate } from '@angular/animations';
import { ChartOptions, ChartDataset } from 'chart.js';
import { CommonModule } from '@angular/common';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { NgChartsModule } from 'ng2-charts';


@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css'],
  animations: [
    trigger('fadeIn', [
      transition(':enter', [
        style({ opacity: 0 }),
        animate('400ms ease-out', style({ opacity: 1 }))
      ])
    ])
  ]
})
export class DashboardComponent implements OnInit {
  summaryCards = [
    { title: 'Servidores Activos', value: 8, icon: 'cloud_done', cols: 2, rows: 1 },
    { title: 'Usuarios Registrados', value: 354, icon: 'group', cols: 1, rows: 1 },
    { title: 'Archivos Subidos', value: 1200, icon: 'folder', cols: 1, rows: 1 },
    { title: 'Instancias AWS', value: 5, icon: 'cloud_queue', cols: 2, rows: 1 }
  ];

  lineChartData: ChartDataset<'line'>[] = [
    { data: [65, 59, 80, 81, 56, 55, 40], label: 'Sesiones' }
  ];
  lineChartLabels: string[] = ['Lun', 'Mar', 'Mié', 'Jue', 'Vie', 'Sáb', 'Dom'];

  barChartData: ChartDataset<'bar'>[] = [
    { data: [28, 48, 40, 19, 86, 27, 90], label: 'Usuarios nuevos' }
  ];
  barChartLabels = this.lineChartLabels;

  chartOptions: ChartOptions = { responsive: true };
  chartLegend = true;

  ngOnInit(): void { }
}
