import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { HttpClientModule } from '@angular/common/http';
import { AuthService } from './core/auth.service';
import { trigger, transition, style, animate, query, group } from '@angular/animations';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],    // o styles: []
  animations: [
    trigger('routeAnimations', [
      transition('* <=> *', [
        query(':enter, :leave', style({ position: 'fixed', width: '100%' }), { optional: true }),
        group([
          query(':enter', [style({ opacity: 0 }), animate('300ms', style({ opacity: 1 }))], { optional: true }),
          query(':leave', [style({ opacity: 1 }), animate('200ms', style({ opacity: 0 }))], { optional: true })
        ])
      ])
    ])
  ]
})

export class AppComponent implements OnInit {
  isLogged = false;
  userName?: string;

  constructor(public auth: AuthService) { }

  ngOnInit(): void {
    this.auth.getProfile().subscribe({
      next: profile => {
        this.isLogged = true;
        this.userName = profile.userName;
      },
      error: () => {
        this.isLogged = false;
      }
    });
  }

  logout(): void {
    window.location.href = `${environment.apiUrl}/Auth/logout`;
  }
}
