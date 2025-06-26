import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { catchError, map, tap } from 'rxjs/operators';
import { User } from '../models/user.model';
import { ProfileResponse, UpdateProfileRequest } from '../models/profile.model';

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
  private _s3Prefix = new BehaviorSubject<string>('');

  // No usaremos claves de localStorage
  private loggedIn$ = new BehaviorSubject<boolean>(false);
  private _currentUser: User | null = null;

  get currentUser(): User | null {
    return this._currentUser;
  }

  constructor(private http: HttpClient, private router: Router) {
    // Verificar autenticación al iniciar
    this.isAuthenticated().subscribe(isLoggedIn => {
      this.loggedIn$.next(isLoggedIn);

      // Si está autenticado, cargar datos del perfil
      if (isLoggedIn) {
        this.getProfile().subscribe(
          profile => {
            if (profile) {
              // Almacenar la información del usuario en memoria
              this._currentUser = {
                id: profile.userId || 0,
                userName: profile.userName,
                email: profile.email,
                // Otros campos necesarios
              };

              // Cargar el prefijo S3 si existe
              if (profile.s3Prefix) {
                this._s3Prefix.next(profile.s3Prefix);
              }

              // Determinar si es admin
              if (profile.isAdmin) {
                this.isAdminSubject.next(true);
              }
            }
          }
        );
      }
    });
  }

  /** Registro */
  register(): void {
    window.location.href = `${environment.apiUrl}/Auth/register`;
  }


  /** Login */
  login() {
   // window.location.href = `${environment.apiUrl}/Auth/login`;
   // window.location.href =  
    //  `${environment.cognito.domain}/login?response_type=code`
    //  + `&client_id=${environment.cognito.clientId}`
    //  + `&redirect_uri=${encodeURIComponent(environment.apiUrl + '/api/Auth/callback')}`;
  //    window.location.href =
   // `${environment.cognito.domain}/login` +
   // `?response_type=code&scope=email%20openid%20profile` +
   // `&client_id=${environment.cognito.clientId}` +
   // `&redirect_uri=${encodeURIComponent(
    //     environment.apiUrl + '/api/Auth/callback'
    //  )}`;
     window.location.href = `${environment.apiUrl}/Auth/login`;

   }





  /**
   * Verifica autenticación mediante cookies
   */
  isAuthenticated(): Observable<boolean> {
    return this.http.get(
      `${environment.apiUrl}/Auth/validate`,
      { observe: 'response', withCredentials: true }
    ).pipe(
      map(resp => resp.status === 204),
      catchError(() => of(false))
    );
  }


  getS3Prefix(): Observable<string> {
    return this._s3Prefix.asObservable();
  }

  public isAdmin(): boolean {
    return this.isAdminSubject.value;
  }


  /** Carga perfil completo, guardando userId y s3Prefix */
  loadProfile(): Observable<ProfileResponse> {
    return this.http.get<ProfileResponse>(`${environment.apiUrl}/Auth/profile`, {
      withCredentials: true
    }).pipe(
      tap(p => {
        this._currentUser = { id: p.userId, userName: p.userName, email: p.email, groups: p.groups };
        this._s3Prefix.next(p.s3Prefix);
        this.isAdminSubject.next(p.isAdmin);
      })
    );
  }

  /** PERFIL **/
  getProfile() {
    return this.http.get<any>(`${environment.apiUrl}/Auth/profile`, {
      withCredentials: true
    });
  }

  updateProfile(data: UpdateProfileRequest): Observable<void> {
    return this.http.put<void>(`${environment.apiUrl}/Auth/profile`, data, {
      withCredentials: true
    });
  }



  /** Logout */
  logout(): void {
    const spa = window.location.origin.endsWith('/')
      ? window.location.origin
      : window.location.origin + '/';

    window.location.href =
      `${environment.apiUrl}/Auth/logout?returnUrl=${encodeURIComponent(spa)}`;
  }


  private finishLogout(): void {
    // 2. Limpiamos cualquier dato en memoria / localStorage
    this._currentUser = null;
    localStorage.clear();
    sessionStorage.clear();

    // 3. Volvemos a la home y forzamos recarga para empezar “en limpio”
    this.router.navigateByUrl('/')
      .then(() => location.reload());
  }


  deleteAccount() {
    return this.http.delete(`${environment.apiUrl}/Auth/account`,
      { withCredentials: true });
  }



  isLoggedIn(): Observable<boolean> {
    return this.loggedIn$.asObservable();
  }

  getCurrentUserId(): number {
    return this._currentUser?.id ?? 0;
  }

  /** Devuelve el prefijo S3 tal como está ahora (sincrónicamente) */
  getCurrentS3Prefix(): string {
    return this._s3Prefix.value;
  }

}
