import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ExpenseService {

  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getExpensesByRequest(travelRequestId: number) {
    return this.http.get<any[]>(
      `${this.apiUrl}/Expenses/request/${travelRequestId}`
    );
  }

  submitExpense(userId: number, formData: FormData) {
    return this.http.post(
      `${this.apiUrl}/Expenses/submit/${userId}`,
      formData,
      { responseType: 'text' }
    );
  }

  getPendingExpenses() {
  return this.http.get<any[]>(
    `${this.apiUrl}/Expenses/pending`
  );
}

approveExpense(expenseId: number, financeUserId: number) {
  return this.http.put(
    `${this.apiUrl}/Expenses/approve/${expenseId}/${financeUserId}`,
    {},
    { responseType: 'text' }
  );
}

rejectExpense(expenseId: number, financeUserId: number) {
  return this.http.put(
    `${this.apiUrl}/Expenses/reject/${expenseId}/${financeUserId}`,
    {},
    { responseType: 'text' }
  );
}

reimburseExpense(expenseId: number, financeUserId: number) {
  return this.http.put(
    `${this.apiUrl}/Expenses/reimburse/${expenseId}/${financeUserId}`,
    {},
    { responseType: 'text' }
  );
}
}
