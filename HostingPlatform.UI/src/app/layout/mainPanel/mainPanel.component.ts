import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';
import { AuthService } from '../../core/auth.service';

interface RouteInfo {
  path: string;
  title: string;
  icon: string;
}

/**
 * Componente de la barra lateral (sidebar) basado en Paper Dashboard.
 */
@Component({
  selector: 'app-sidebar',
  templateUrl: './mainPanel.component.html',
  styleUrls: ['./mainPanel.component.scss']
})
export class SidebarComponent implements OnInit {
  @Input() collapsed = false;
  /** Lista de ítems del menú */
  menuItems: RouteInfo[] = [
    { path: '/dashboard', title: 'Dashboard', icon: 'nc-bank' },
    { path: '/aws', title: 'Instancias AWS', icon: 'nc-cloud-upload-94' },
    { path: '/files', title: 'Archivos', icon: 'nc-paper' },
    { path: '/profile', title: 'Perfil', icon: 'nc-single-02' },
    // Añade aquí nuevas rutas si lo necesitas
  ];

  currentYear = new Date().getFullYear()
  notifications: string[] = [];


  /** Ruta actualmente activa (para marcar el <li> correspondiente) */
  activeRoute = '';
  constructor(
    private router: Router,
    private auth: AuthService
  ) { }

  ngOnInit(): void {
    // Escuchar eventos de navegación para actualizar activeRoute
      this.router.events
          .pipe(
              // Aquí convertimos filter en un type-guard:
              filter((e): e is NavigationEnd => e instanceof NavigationEnd)
            )
          .subscribe(e => {
              // Ahora TS sabe que `e` es NavigationEnd
                this.activeRoute = e.urlAfterRedirects;
          });

    this.notifications = [
      'Nuevo archivo subido',
      'Instancia AWS detenida',
      'Usuario registrado'
    ];
  }

  /** Devuelve true si la ruta pasada coincide con la activa */
  isActive(path: string): boolean {
    return this.activeRoute === path;
  }

  /** lo invocamos desde fuera para abrir/cerrar */
  toggle() {
    this.collapsed = !this.collapsed;
  }

  /** Cierra sesión */
  logout(): void {
    this.auth.logout();
  }




  /** Emite para que el parent (AppComponent) abra/cierre el sidebar */
  @Output() toggleSidebar = new EventEmitter<void>();

  pageTitle = 'Dashboard';           // Opcionalmente lo puedes actualizar dinámicamente
  searchQuery = '';     // Aquí puedo cargar tus notificaciones reales

  onSearch() {
    console.log('Buscando:', this.searchQuery);
    // TODO: redirigir o lanzar evento con el término de búsqueda
  }

  onToggleGrid() {
    console.log('Toggle grid view');
    // TODO: alternar layout, pestañas, etc.
  }

  viewNotification(index: number) {
    console.log('Ver notificación:', this.notifications[index]);
    // TODO: navegar a detalle de notificación
  }

  goToProfile() {
    this.router.navigate(['/profile']);
  }

  onOpenSettings() {
    console.log('Abrir modal de ajustes');
    // TODO: mostrar diálogo de ajustes
  }

}
