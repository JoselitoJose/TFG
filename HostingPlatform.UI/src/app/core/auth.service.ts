import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import { BehaviorSubject, Observable } from 'rxjs';
import { tap } from 'rxjs/operators';

interface LoginResponse {
  idToken: string;
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  userId: number;
  userName: string;
  s3Prefix: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly TOKEN_KEY = 'idToken';
  private readonly USER_ID = 'userId';
  private loggedIn$ = new BehaviorSubject<boolean>(!!this.getToken());

  constructor(private http: HttpClient, private router: Router) { }

  /** Registro */
  register(data: { username: string; email: string; password: string }): Observable<any> {
    return this.http.post(`${environment.apiUrl}/Auth/register`, {
      UserName: data.username,
      Email: data.email,
      Password: data.password
    });
  }

  /** Login */
  login(credentials: { EmailOrUserName: string; Password: string }): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/Auth/login`, credentials)
      .pipe(
        tap(res => {
          // antes res.token que estaba mal
          localStorage.setItem(this.TOKEN_KEY, res.idToken);
          localStorage.setItem(this.USER_ID, res.userId.toString());
          this.loggedIn$.next(true);
        })
      );
  }


  /** Logout */
  logout() {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.USER_ID);
    this.loggedIn$.next(false);
    this.router.navigate(['/login']);
  }

  isLoggedIn(): boolean {
    return this.loggedIn$.value;
  }

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  getCurrentUserId(): number {
    return Number(localStorage.getItem(this.USER_ID) || '0');
  }
}
