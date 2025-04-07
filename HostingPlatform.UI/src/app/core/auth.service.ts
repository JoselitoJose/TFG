import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import { tap } from 'rxjs/operators';
import { Observable, BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private tokenKey = 'authToken';
  private loggedIn = new BehaviorSubject<boolean>(this.hasToken());

  constructor(private http: HttpClient, private router: Router) { }

  private hasToken(): boolean {
    return !!localStorage.getItem(this.tokenKey);
  }

  isLoggedIn(): boolean {
    return this.loggedIn.value;
  }

  // Simula el login. Cambia esta llamada al endpoint real cuando esté disponible.
  login(credentials: { EmailOrUserName: string; Password: string }): Observable<any> {
    const payload = {
      EmailOrUserName: credentials.EmailOrUserName,
      Password: credentials.Password
    };
    return this.http.post<{ token: string, userId: number }>(`${environment.apiUrl}/Auth/login`, payload)
      .pipe(
        tap(response => {
          localStorage.setItem(this.tokenKey, response.token);
          localStorage.setItem('userId', response.userId.toString());
          this.loggedIn.next(true);
        })
      );
  }

  getCurrentUserId(): number {
    return parseInt(localStorage.getItem('userId') || '0', 10);
  }




  logout() {
    localStorage.removeItem(this.tokenKey);
    this.loggedIn.next(false);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }
}
