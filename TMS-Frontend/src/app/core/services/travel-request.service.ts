import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TravelRequestService {

  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) { }

  getMyRequests(userId: number) {
    return this.http.get<any[]>(`${this.apiUrl}/TravelRequests/my/${userId}`);
  }

  getRequestById(requestId: number) {
    return this.http.get<any>(`${this.apiUrl}/TravelRequests/${requestId}`);
  }

  saveDraft(userId: number, data: any) {
    return this.http.post(
      `${this.apiUrl}/TravelRequests/draft/${userId}`,
      data,
      { responseType: 'text' }
    );
  }

  submitRequest(userId: number, data: any) {
    return this.http.post(
      `${this.apiUrl}/TravelRequests/submit/${userId}`,
      data,
      { responseType: 'text' }
    );
  }

  updateDraft(requestId: number, data: any) {
    return this.http.put(
      `${this.apiUrl}/TravelRequests/draft/${requestId}`,
      data,
      { responseType: 'text' }
    );
  }

  getManagerPendingRequests(managerId: number) {
  return this.http.get<any[]>(
    `${this.apiUrl}/Approvals/manager/pending/${managerId}`
  );
}

managerApproveRequest(requestId: number, managerId: number) {
  return this.http.put(
    `${this.apiUrl}/Approvals/manager/approve/${requestId}/${managerId}`,
    {},
    { responseType: 'text' }
  );
}

managerRejectRequest(requestId: number, managerId: number) {
  return this.http.put(
    `${this.apiUrl}/Approvals/manager/reject/${requestId}/${managerId}`,
    {},
    { responseType: 'text' }
  );
}

getFinancePendingRequests() {
  return this.http.get<any[]>(
    `${this.apiUrl}/Approvals/finance/pending`
  );
}

financeApproveRequest(requestId: number, financeUserId: number) {
  return this.http.put(
    `${this.apiUrl}/Approvals/finance/approve/${requestId}/${financeUserId}`,
    {},
    { responseType: 'text' }
  );
}

financeRejectRequest(requestId: number, financeUserId: number) {
  return this.http.put(
    `${this.apiUrl}/Approvals/finance/reject/${requestId}/${financeUserId}`,
    {},
    { responseType: 'text' }
  );
}
}