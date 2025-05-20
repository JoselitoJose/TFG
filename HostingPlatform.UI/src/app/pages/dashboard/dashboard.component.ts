import { Component, OnInit } from '@angular/core';
import { ChartDataset, ChartOptions } from 'chart.js';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  summaryCards = [
    { title: 'Visitas', icon: 'show_chart', value: 1245, cols: 1, rows: 1 },
    { title: 'Usuarios Nuevos', icon: 'person_add', value: 87, cols: 1, rows: 1 },
    { title: 'Descargas', icon: 'file_download', value: 342, cols: 1, rows: 1 },
    { title: 'Errores', icon: 'error', value: 5, cols: 1, rows: 1 }
  ];

  // ** Gráfica de líneas **
  public lineChartData: ChartDataset<'line'>[] = [
    { data: [12, 19, 3, 5, 2, 3], label: 'Visitas semanales' }
  ];
  public lineChartLabels: string[] = ['Lun', 'Mar', 'Mié', 'Jue', 'Vie', 'Sáb'];

  // ** Gráfica de barras **
  public barChartData: ChartDataset<'bar'>[] = [
    { data: [5, 10, 15, 8, 7, 9], label: 'Usuarios nuevos' }
  ];
  public barChartLabels: string[] = ['Lun', 'Mar', 'Mié', 'Jue', 'Vie', 'Sáb'];

  public chartOptions: ChartOptions = { responsive: true };
  public chartLegend = true;

  constructor() { }

  ngOnInit(): void { }
}
