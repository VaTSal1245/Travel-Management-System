import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getUsers() {
    return this.http.get<any[]>(`${this.apiUrl}/Users`);
  }

  getRoles() {
    return this.http.get<any[]>(`${this.apiUrl}/Users/roles`);
  }

  getDepartments() {
    return this.http.get<any[]>(`${this.apiUrl}/Users/departments`);
  }

  addUser(data: any) {
    return this.http.post(
      `${this.apiUrl}/Users`,
      data,
      { responseType: 'text' }
    );
  }

  updateUser(userId: number, data: any) {
    return this.http.put(
      `${this.apiUrl}/Users/${userId}`,
      data,
      { responseType: 'text' }
    );
  }

  changeStatus(userId: number) {
    return this.http.put(
      `${this.apiUrl}/Users/change-status/${userId}`,
      {},
      { responseType: 'text' }
    );
  }
}
