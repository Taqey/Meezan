export interface AuthUser {
  id: string;
  email: string;
  fullName: string;
  roles: string[];
  twoFactorEnabled?: boolean;
  phoneNumber?: string | null;
  emailConfirmed?: boolean;
}
