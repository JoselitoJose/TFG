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

    listFiles(userId: number, prefix: string = ''): Observable<UserFile[]> {
      let params = new HttpParams().set('userId', userId.toString());
      if (prefix) {
        params = params.set('prefix', prefix);
      }
      return this.http.get<UserFile[]>(`${this.apiUrl}/list`, { params });
    }


    deleteFile(fileId: number): Observable<any> {
      return this.http.delete(`${this.apiUrl}/${fileId}`);
    }

    // NUEVO: Crear carpeta
    createFolder(userId: number, folderName: string, parentKey: string = ''): Observable<UserFile> {
      return this.http.post<UserFile>(`${this.apiUrl}/folder`, {
        userId,
        hostingId: null,
        parentKey,
        folderName
      });
    }

    // NUEVO: Mover o renombrar
    moveFile(fileId: number, newKey: string): Observable<any> {
      return this.http.put<any>(`${this.apiUrl}/move/${fileId}`, { newKey });
    }
}

