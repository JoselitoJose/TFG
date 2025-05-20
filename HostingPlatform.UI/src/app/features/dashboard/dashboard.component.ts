import { Component, OnInit } from '@angular/core';
import { AwsService } from '../../core/aws.service';
import { FileService } from '../../core/file.service';
import { UserService } from '../../core/user.service';
import { AuthService } from '../../core/auth.service';
import Chart from 'chart.js/auto';

interface AwsInstance {
  id: string;
  state: string;
  // otras propiedades según modelo...
}
interface UserFile {
  id: number;
  fileName?: string;
  // otras propiedades...
}
interface User {
  id: number;
  userName: string;
  email: string;
  // otras propiedades...
}

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  // Métricas AWS
  totalInstances: number = 0;
  runningInstances: number = 0;
  stoppedInstances: number = 0;
  // Archivos recientes
  recentFiles: UserFile[] = [];
  // Gráfico de nuevos usuarios (datos y referencia Chart.js)
  private userChart: any;
  // Datos de nuevos usuarios por mes (ejemplo)
  userChartLabels: string[] = ["Ene", "Feb", "Mar", "Abr", "May", "Jun"];
  userChartData: number[] = [];

  constructor(
    private awsService: AwsService,
    private fileService: FileService,
    private userService: UserService,
    private authService: AuthService
  ) { }

  ngOnInit(): void {
    // Cargar datos de instancias AWS
    this.awsService.listInstances().subscribe({
      next: (instances: AwsInstance[]) => {
        this.totalInstances = instances.length;
        // Suponemos que el modelo tiene 'state' para determinar si está activa
        this.runningInstances = instances.filter(inst => inst.state === 'running').length;
        this.stoppedInstances = instances.filter(inst => inst.state !== 'running').length;
      },
      error: err => console.error('Error obteniendo instancias AWS', err)
    });

    // Cargar archivos recientes del usuario (limitado a 5 últimos)
    const currentUserId = this.authService.getCurrentUserId();
    this.fileService.listFiles(currentUserId).subscribe({
      next: (files: UserFile[]) => {
        // Ordenar por ID descendente como aproximación a "recientes"
        this.recentFiles = files.sort((a, b) => b.id - a.id).slice(0, 5);
      },
      error: err => console.error('Error listando archivos', err)
    });

    /*
    // Cargar datos de usuarios para gráfico
    this.userService.getAllUsers().subscribe({
      next: (users: User[]) => {
        const totalUsers = users.length;
        // Generar datos de ejemplo de nuevos usuarios por mes a partir del total
        // (Aquí simplemente distribuimos el total de forma creciente sobre los últimos 6 meses)
        const avgPerMonth = Math.floor(totalUsers / this.userChartLabels.length);
        let cumulative = 0;
        this.userChartData = this.userChartLabels.map((_, idx) => {
          let val = avgPerMonth;
          // Para variación, aumentamos ligeramente mes a mes
          val += Math.floor(idx * 0.2 * avgPerMonth);
          cumulative += val;
          return val;
        });
        // Inicializar gráfico con los datos calculados
        this.initUserChart();
      },
      error: err => console.error('Error obteniendo usuarios', err)
    });
    */
  }

  initUserChart(): void {
    const canvas: any = document.getElementById('userChart');
    if (canvas) {
      const ctx = canvas.getContext('2d');
      this.userChart = new Chart(ctx, {
        type: 'line',
        data: {
          labels: this.userChartLabels,
          datasets: [{
            label: "Nuevos Usuarios",
            data: this.userChartData,
            borderColor: "#51cbce",
            backgroundColor: "rgba(81,203,206,0.2)",
            fill: true,
            tension: 0.4
          }]
        },
        options: {
          responsive: true,
          plugins: {
            legend: { display: false }
          },
          scales: {
            y: { beginAtZero: true, ticks: { precision: 0 } }
          }
        }
      });
    }
  }
}
