export interface ProfileResponse {
  userId: number;
  userName: string;
  email: string;
  firstName?: string;
  lastName?: string;
  s3Prefix: string;
  isAdmin: boolean;
  groups?: string[];
}


export interface UpdateProfileRequest {
  userName: string;
  email: string;
  firstName?: string;
  lastName?: string;
}
