export interface User {
  id?: number;          // ID local (userId)
  userName: string;
  email: string;
  firstName?: string;   // ahora lo tenemos
  lastName?: string;
  s3Prefix?: string;

  groups?: string[];
}
