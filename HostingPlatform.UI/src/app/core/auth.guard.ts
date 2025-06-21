// src/app/core/auth.guard.ts

import { Injectable } from '@angular/core';
import {
  CanActivate,
  Router,
  UrlTree,
  ActivatedRouteSnapshot,
  RouterStateSnapshot
} from '@angular/router';
import { Observable } from 'rxjs';
import { map, tap } from 'rxjs/operators';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  constructor(
    private auth: AuthService,
    private router: Router
  ) { }

  canActivate(): Observable<boolean> {
    return this.auth.isAuthenticated().pipe(
      tap(loggedIn => {
        if (!loggedIn) this.router.navigate(['/login']);
      })
    );
  }

}



  /*
  canActivate(): boolean {
    const token = localStorage.getItem('idToken') || localStorage.getItem('authToken');
    if (!token) {
      // No hay token → redirige al login
      this.router.navigate(['/login']);
      return false;
    }

    try {
      const decoded: any = this.decodeJwt(token);
      // decoded.exp es un timestamp en segundos. Multiplicamos por 1000 para milisegundos
      if (Date.now() < decoded.exp * 1000) {
        // Token aún válido
        return true;
      }
    } catch (e) {
      console.error('Error decodificando token JWT', e);
    }

    // Si llegamos aquí, el token expiró o no pudimos decodificarlo
    localStorage.removeItem('idToken');
    localStorage.removeItem('authToken');
    this.router.navigate(['/login']);
    return false;
  }

  */
