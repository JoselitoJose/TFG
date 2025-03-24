import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';
import { AwsInstance } from '../models/instance.model';

@Injectable({
  providedIn: 'root'
})
export class AwsService {
  private apiUrl = `${environment.apiUrl}/Aws`;

  constructor(private http: HttpClient) { }

  launchInstance(): Observable<any> {
    return this.http.post(`${this.apiUrl}/launch`, {});
  }

  listInstances(): Observable<any> {
    return this.http.get(`${this.apiUrl}/instances`);
  }

  stopInstance(instanceId: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/stop`, { instanceId });
  }

  terminateInstance(instanceId: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/terminate`, { instanceId });
  }
}
