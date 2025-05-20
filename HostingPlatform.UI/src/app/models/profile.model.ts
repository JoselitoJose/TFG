export interface ProfileResponse {
  userId: number;
  userName: string;
  email: string;
  firstName?: string;
  lastName?: string;
  s3Prefix: string;
  groups?: string[];
}

export interface UpdateProfileRequest {
  userName: string;
  email: string;
  firstName?: string;
  lastName?: string;
}
