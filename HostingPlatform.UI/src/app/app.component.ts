import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { HttpClientModule } from '@angular/common/http';
import { AuthService } from './core/auth.service';
import { trigger, transition, style, animate, query, group } from '@angular/animations';
import { Observable } from 'rxjs';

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

export class AppComponent {
  loggedIn$: Observable<boolean>;
  constructor(public authService: AuthService) { 
    this.loggedIn$ = this.authService.getLoggedInObs();
  }

  prepareRoute(outlet: RouterOutlet) {
    return outlet?.activatedRouteData?.['animation'];
  }
  logout(): void {
    this.authService.logout();
  }
}
