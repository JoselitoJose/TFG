// src/app/core/auth.guard.ts
import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  constructor(private router: Router) { }

  // Esta función extrae y parsea la segunda parte del JWT (el payload)
  private decodeJwt(token: string): any {
    // 1) Obtiene la parte central del JWT y corrige Base64URL → Base64
    const b64 = token.split('.')[1]
      .replace(/-/g, '+')
      .replace(/_/g, '/');
    // 2) Decodifica de Base64 a UTF-8
    const json = decodeURIComponent(atob(b64)
      .split('')
      .map(c => '%' + c.charCodeAt(0).toString(16).padStart(2, '0'))
      .join(''));
    // 3) Parsea el JSON resultante
    return JSON.parse(json);
  }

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
}
