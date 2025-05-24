import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import { BehaviorSubject, Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { User } from '../models/user.model';
import { ProfileResponse, UpdateProfileRequest } from '../models/profile.model';
import jwt_decode from 'jwt-decode';

interface LoginResponse {
  idToken: string;
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  userId: number;
  userName: string;
  s3Prefix: string;
  isAdmin: boolean;
}


@Injectable({ providedIn: 'root' })
export class AuthService {
  private isAdminSubject = new BehaviorSubject<boolean>(false);
  public isAdmin$: Observable<boolean> = this.isAdminSubject.asObservable();

  private readonly TOKEN_KEY = 'idToken';
  private readonly USER_ID = 'userId';
  private loggedIn$ = new BehaviorSubject<boolean>(!!this.getToken());

  private _currentUser: User | null = null;
  get currentUser(): User | null {
    return this._currentUser;
  }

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
          localStorage.setItem('s3Prefix', res.s3Prefix); //guardo el prefijo de S3 para usarlo en el servicio de archivos
          // guardamos flag de admin
          localStorage.setItem('isAdmin', JSON.stringify(res.isAdmin));
          this.isAdminSubject.next(res.isAdmin)

          this.loggedIn$.next(true);
        })
      );
  }

  getS3Prefix(): string {
    return localStorage.getItem('s3Prefix') || '';
  }


  public isAdmin(): boolean {
    return this.isAdminSubject.value
      || JSON.parse(localStorage.getItem('isAdmin') || 'false');
  }

  /*
  isAdmin(): boolean {
    const token = this.getToken();            // asegúrate de tener getToken()
    if (!token) return false;
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return payload.role === 'admin';
    } catch {
      return false;
    }
  }*/

  //exponer el estado de login como observable para alternar la vista del layout
  getLoggedInObs(): Observable<boolean> {
    return this.loggedIn$.asObservable();
  }




  loadProfile(): Observable<ProfileResponse> {
    return this.http.get<ProfileResponse>('/api/auth/profile').pipe(
      tap(p => {
        this._currentUser = {
          id: p.userId,
          userName: p.userName,
          email: p.email,
          // …
          groups: p.groups    // <<< aquí cargamos los grupos
        };
      })
    );
  }

  /*
  isAdmin(): boolean {
    return this._currentUser?.groups?.includes('Admins') ?? false;
  }*/


  /** PERFIL **/
  getProfile(): Observable<ProfileResponse> {
    return this.http.get<ProfileResponse>(`${environment.apiUrl}/Auth/profile`);
  }

  updateProfile(data: UpdateProfileRequest): Observable<void> {
    return this.http.put<void>(`${environment.apiUrl}/Auth/profile`, data);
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
