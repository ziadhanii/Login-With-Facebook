import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, from, throwError } from 'rxjs';
import { tap, catchError, switchMap } from 'rxjs/operators';
import { AuthResponse, User } from '../models/user.model';
import { environment } from '../../environments/environment';

declare const FB: any;

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly TOKEN_KEY = 'jwt_token';
  private readonly USER_KEY = 'user_data';

  private currentUserSubject = new BehaviorSubject<User | null>(this.getStoredUser());
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {}

  get token(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  get isLoggedIn(): boolean {
    return !!this.token;
  }

  get currentUser(): User | null {
    return this.currentUserSubject.value;
  }

  private getStoredUser(): User | null {
    const raw = localStorage.getItem(this.USER_KEY);
    return raw ? JSON.parse(raw) : null;
  }

  private saveSession(response: AuthResponse): void {
    localStorage.setItem(this.TOKEN_KEY, response.token);
    localStorage.setItem(this.USER_KEY, JSON.stringify(response.user));
    this.currentUserSubject.next(response.user);
  }

  loginWithFacebook(): Observable<AuthResponse> {
    return from(this.getFacebookAccessToken()).pipe(
      switchMap(accessToken =>
        this.http.post<AuthResponse>(`${environment.apiUrl}/api/auth/facebook`, { accessToken })
      ),
      tap(response => this.saveSession(response)),
      catchError(err => throwError(() => new Error(err?.error?.message || 'Login failed')))
    );
  }

  private getFacebookAccessToken(): Promise<string> {
    return new Promise((resolve, reject) => {
      FB.login(
        (response: any) => {
          if (response.authResponse) {
            resolve(response.authResponse.accessToken);
          } else {
            reject(new Error('Facebook login was cancelled or failed'));
          }
        },
        { scope: 'email,public_profile' }
      );
    });
  }

  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.USER_KEY);
    this.currentUserSubject.next(null);
    try {
      FB.logout(() => {});
    } catch (_) {}
  }
}
