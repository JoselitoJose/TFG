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
    const token = this.auth.getToken();

    console.log('[Interceptor1] Petición a:', req.url);
    console.log('[Interceptor2] Token encontrado:', token);
    if (token) {
      const authReq = req.clone({
        headers: req.headers.set('Authorization', 'Bearer ' + token)
      });
      console.log('[Interceptor3] Cabeceras modificadas:', authReq.headers.keys(), authReq.headers.get('Authorization'));

      return next.handle(authReq);
    }
    return next.handle(req);
  }
}
