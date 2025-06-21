import { Injectable } from '@angular/core';
import {
  HttpInterceptor,
  HttpRequest,
  HttpHandler,
  HttpEvent
} from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';

@Injectable()
export class TokenInterceptor implements HttpInterceptor {
  constructor(private auth: AuthService) { }

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    // Ya no necesitamos agregar un token manualmente
    // porque las cookies se envían automáticamente con withCredentials:true

    // Si usas el credentialsInterceptor, esto ya se hace allí
    const authReq = req.clone({
      withCredentials: true
    });

    return next.handle(authReq);
  }
}
