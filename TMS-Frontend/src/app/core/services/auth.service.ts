import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  login(loginData: any) {
    return this.http.post<any>(`${this.apiUrl}/Auth/login`, loginData);
  }

  saveLoginData(response: any): void {
    localStorage.setItem('token', response.token);
    localStorage.setItem('role', response.role);
    localStorage.setItem('userId', response.userId);

    if (response.employeeId) {
      localStorage.setItem('employeeId', response.employeeId);
    }

    if (response.managerId) {
      localStorage.setItem('managerId', response.managerId);
    }
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  getRole(): string | null {
    return localStorage.getItem('role');
  }

  getUserId(): string | null {
    return localStorage.getItem('userId');
  }

  getEmployeeId(): string | null {
    return localStorage.getItem('employeeId');
  }

  getManagerId(): string | null {
    return localStorage.getItem('managerId');
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }

  logout(): void {
    localStorage.clear();
    this.router.navigate(['/login']);
  }
}
