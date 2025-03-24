export interface UserFile {
  id: number;
  userId: number;
  hostingId?: number;
  fileName: string;
  fileKey: string;
  s3Url?: string;
  uploadDate: Date;
}
