import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';
import { UserFile } from '../models/file.model';

@Injectable({
  providedIn: 'root'
})
export class FileService {
  private apiUrl = `${environment.apiUrl}/Files`;

  constructor(private http: HttpClient) { }

  /*
  uploadFile(formData: FormData): Observable<any> {
    return this.http.post(`${this.apiUrl}/upload`, formData);
  }
  */
  uploadFile(formData: FormData): Observable<any> {
    return this.http.post(`${environment.apiUrl}/Files/upload`, formData);
  }

  listFiles(userId: number, hostingId?: number): Observable<UserFile[]> {
    let params = new HttpParams().set('userId', userId.toString());
    if (hostingId) {
      params = params.set('hostingId', hostingId.toString());
    }
    return this.http.get<UserFile[]>(`${this.apiUrl}/list`, { params });
  }

  deleteFile(fileId: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${fileId}`);
  }
}
