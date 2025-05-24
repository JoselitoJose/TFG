// src/app/core/folder-depth.pipe.ts
import { Pipe, PipeTransform } from '@angular/core';
import { UserFile } from '../models/file.model';

@Pipe({ name: 'folderDepth' })
export class FolderDepthPipe implements PipeTransform {
  transform(files: UserFile[], prefix: string): UserFile[] {
    // Filtra sólo el nivel inmediato bajo `prefix`
    return files.filter(f => {
      // Ruta relativa tras quitar el prefix
      let rel = prefix ? f.fileKey.replace(prefix, '') : f.fileKey;
      // Quita posible "/" inicial
      if (rel.startsWith('/')) rel = rel.slice(1);

      // Si es carpeta (termina en "/"), el resto no debe contener más "/"
      if (f.fileKey.endsWith('/')) {
        const name = rel.slice(0, -1);
        return name !== '' && !name.includes('/');
      }
      // Si es archivo, no debe contener "/"
      return !rel.includes('/');
    });
  }
}
