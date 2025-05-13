import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { HttpClientModule } from '@angular/common/http';
import { AuthService } from './core/auth.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']       // o styles: []
})
/*
@Component({
  selector: 'app-root',
 // standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterLink,
    MatToolbarModule,
    MatButtonModule,
    HttpClientModule  // Agregae HttpClientModule aquí
  ],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
  /*template: `
    <mat-toolbar color="primary">
      <span>HostingPlatform</span>
      <span style="flex: 1 1 auto;"></span>
      <button mat-button *ngIf="authService.isLoggedIn()" (click)="logout()">Logout</button>
    </mat-toolbar>
    <router-outlet></router-outlet>
  `,
  styles: []
})
*/
export class AppComponent {
  constructor(public authService: AuthService) { }

  logout(): void {
    this.authService.logout();
  }
}
