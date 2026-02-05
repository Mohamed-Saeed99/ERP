import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { environment } from '../../env/environment';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  baseUrl = environment.baseUrl;
  private allowedPagesCache = new Map<string, Observable<any>>();
  private loggedIn = new BehaviorSubject<boolean>(false);
  isLoggedIn$ = this.loggedIn.asObservable();
  constructor(private http: HttpClient) {}

  login(data: { email: string; password: string }): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}Auth/Login`, data).pipe(
      tap((response) => {
        if (response?.isSuccess && response.result?.token) {
          const user = response.result;

          sessionStorage.setItem('userId', user.userId);
          sessionStorage.setItem('token', user.token);
          sessionStorage.setItem('userName', user.userName ?? '');
          sessionStorage.setItem('fullName', user.fullName ?? '');
          sessionStorage.setItem('role', user.role);
          sessionStorage.setItem('pages', user.pages.join(','));
          sessionStorage.setItem('features', user.features.join(','));
        }
      }),
    );
  }

  logout() {
    sessionStorage.clear();
    this.loggedIn.next(false);
  }

  get features(): string[] {
    const f = sessionStorage.getItem('features');
    return f ? f.split(',') : [];
  }

  hasFeature(feature: string): boolean {
    if (this.hasFullAccess()) return true;
    return this.features.includes(feature);
  }

  hasAnyFeature(features: string[]): boolean {
    if (this.hasFullAccess()) return true;
    return features.some((f) => this.features.includes(f));
  }

  hasFullAccess(): boolean {
    return this.features.includes('FullAccess');
  }
  checkLoginStatus() {
    const token = localStorage.getItem('token');
    this.loggedIn.next(!!token);
  }

  isLoggedIn(): boolean {
    return sessionStorage.getItem('token') !== null;
  }

  register(data: any) {
    return this.http.post<any>(`${this.baseUrl}Auth/register`, data);
  }
}
