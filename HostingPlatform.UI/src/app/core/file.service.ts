import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';
import { UserFile } from '../models/file.model';

@Injectable({
  providedIn: 'root'
})
export class FileService {

  private base = `${environment.apiUrl}/Files`;
  constructor(private http: HttpClient) { }


  uploadFile(fd: FormData): Observable<UserFile> {
    return this.http.post<UserFile>(`${this.base}/upload`, fd, { withCredentials: true });
  }

  listFiles(prefix = ''): Observable<UserFile[]> {
    let params = new HttpParams();
    if (prefix) params = params.set('prefix', prefix);
    return this.http.get<UserFile[]>(`${this.base}/list`, { params, withCredentials: true });
  }

  deleteFile(id: number) {
    return this.http.delete(
      `${this.base}/${id}`,
      { withCredentials: true }
    );
  }

  /** Crear carpeta (solo prefix) */
  createFolder(folderName: string, parentKey = '') {
    return this.http.post(
      `${this.base}/folder`,
      { folderName, parentKey },
      { withCredentials: true }
    );
  }


  moveFile(id: number, newKey: string) {
    return this.http.put(
      `${this.base}/move/${id}`,
      { newKey },
      { withCredentials: true }
    );
  }
}
