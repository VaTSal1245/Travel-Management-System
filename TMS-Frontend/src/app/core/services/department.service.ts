import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class DepartmentService {

  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getDepartments() {
    return this.http.get<any[]>(`${this.apiUrl}/Departments`);
  }

  addDepartment(data: any) {
    return this.http.post(
      `${this.apiUrl}/Departments`,
      data,
      { responseType: 'text' }
    );
  }

  updateDepartment(departmentId: number, data: any) {
    return this.http.put(
      `${this.apiUrl}/Departments/${departmentId}`,
      data,
      { responseType: 'text' }
    );
  }

  assignManager(departmentId: number, managerId: number) {
    return this.http.put(
      `${this.apiUrl}/Departments/assign-manager/${departmentId}/${managerId}`,
      {},
      { responseType: 'text' }
    );
  }

  getPolicies() {
    return this.http.get<any[]>(`${this.apiUrl}/Departments/policies`);
  }

  addPolicy(data: any) {
    return this.http.post(
      `${this.apiUrl}/Departments/policy`,
      data,
      { responseType: 'text' }
    );
  }
}
