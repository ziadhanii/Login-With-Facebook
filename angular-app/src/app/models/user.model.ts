export interface User {
  id: number;
  facebookId: string;
  name: string;
  email?: string;
  pictureUrl?: string;
}

export interface AuthResponse {
  token: string;
  user: User;
}
