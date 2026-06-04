import { Component, OnInit } from '@angular/core';
import { ExpenseService } from '../../core/services/expense.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-reimbursements',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './reimbursements.component.html',
  styleUrl: './reimbursements.component.scss'
})
export class ReimbursementsComponent implements OnInit {

  expenses: any[] = [];

  isLoading = false;
  errorMessage = '';
  successMessage = '';
  actionLoadingId: number | null = null;

  constructor(private expenseService: ExpenseService) { }

  ngOnInit(): void {
    this.loadPendingExpenses();
  }

  loadPendingExpenses(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.expenseService.getPendingExpenses().subscribe({
      next: (response) => {
        console.log('Pending expenses:', response);
        this.expenses = response;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Pending expenses load error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to load pending expenses.';
        this.isLoading = false;
      }
    });
  }

  approve(item: any): void {
    const expenseId = this.getExpenseId(item);
    const financeUserId = Number(localStorage.getItem('userId'));

    if (!financeUserId) {
      this.errorMessage = 'Finance user ID not found. Please login again.';
      return;
    }

    this.actionLoadingId = expenseId;
    this.errorMessage = '';
    this.successMessage = '';

    this.expenseService.approveExpense(expenseId, financeUserId).subscribe({
      next: () => {
        this.successMessage = 'Expense approved successfully. Now you can reimburse it.';

        item.status = 'Approved';
        item.Status = 'Approved';

        this.actionLoadingId = null;
      },
      error: (error) => {
        console.error('Approve expense error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to approve expense.';
        this.actionLoadingId = null;
      }
    });
  }

  reject(item: any): void {
    const expenseId = this.getExpenseId(item);
    const financeUserId = Number(localStorage.getItem('userId'));

    if (!financeUserId) {
      this.errorMessage = 'Finance user ID not found. Please login again.';
      return;
    }

    this.actionLoadingId = expenseId;
    this.errorMessage = '';
    this.successMessage = '';

    this.expenseService.rejectExpense(expenseId, financeUserId).subscribe({
      next: () => {
        this.successMessage = 'Expense rejected successfully.';

        item.status = 'Rejected';
        item.Status = 'Rejected';

        this.actionLoadingId = null;
      },
      error: (error) => {
        console.error('Reject expense error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to reject expense.';
        this.actionLoadingId = null;
      }
    });
  }

  reimburse(item: any): void {
    const expenseId = this.getExpenseId(item);
    const financeUserId = Number(localStorage.getItem('userId'));

    if (!financeUserId) {
      this.errorMessage = 'Finance user ID not found. Please login again.';
      return;
    }

    this.actionLoadingId = expenseId;
    this.errorMessage = '';
    this.successMessage = '';

    this.expenseService.reimburseExpense(expenseId, financeUserId).subscribe({
      next: () => {
        this.successMessage = 'Expense reimbursed successfully.';

        item.status = 'Reimbursed';
        item.Status = 'Reimbursed';

        this.actionLoadingId = null;
      },
      error: (error) => {
        console.error('Reimburse expense error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to reimburse expense.';
        this.actionLoadingId = null;
      }
    });
  }

  getExpenseId(item: any): number {
    return item.expenseId || item.ExpenseId || item.expenseID || item.id;
  }

  getValue(item: any, ...keys: string[]): any {
    for (const key of keys) {
      if (item[key] !== undefined && item[key] !== null && item[key] !== '') {
        return item[key];
      }
    }

    return '-';
  }

  isSubmitted(item: any): boolean {
    const status = String(this.getValue(item, 'status', 'Status')).toLowerCase();
    return status === 'submitted';
  }

  isApproved(item: any): boolean {
    const status = String(this.getValue(item, 'status', 'Status')).toLowerCase();
    return status === 'approved';
  }

  isReimbursed(item: any): boolean {
    const status = String(this.getValue(item, 'status', 'Status')).toLowerCase();
    return status === 'reimbursed' || status === 'paid';
  }

  hasProof(item: any): boolean {
    const proofPath = this.getValue(item, 'proofFilePath', 'ProofFilePath');

    return !!proofPath &&
      proofPath !== '-' &&
      proofPath !== 'null' &&
      proofPath !== 'undefined';
  }

  viewProof(item: any): void {
  const proofPath = this.getValue(item, 'proofFilePath', 'ProofFilePath');

  if (!proofPath || proofPath === '-') {
    this.errorMessage = 'Proof file not available.';
    return;
  }

  if (proofPath.startsWith('http')) {
    window.open(proofPath, '_blank');
    return;
  }

  const fileName = proofPath.split('\\').pop()?.split('/').pop();

  if (!fileName) {
    this.errorMessage = 'Proof file name not found.';
    return;
  }

  const proofUrl = `https://localhost:7125/expense-proofs/${fileName}`;
  window.open(proofUrl, '_blank');
}

  formatDate(date: string): string {
    if (!date || date === '-') {
      return '-';
    }

    const parsedDate = new Date(date);

    if (isNaN(parsedDate.getTime())) {
      return '-';
    }

    return parsedDate.toLocaleString();
  }

  getStatusClass(status: string): string {
    if (!status || status === '-') {
      return 'status-pending';
    }

    const value = status.toLowerCase();

    if (value.includes('approved') || value.includes('paid') || value.includes('reimbursed')) {
      return 'status-approved';
    }

    if (value.includes('rejected')) {
      return 'status-rejected';
    }
    return 'status-pending';
  }
}
