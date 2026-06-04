import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ExpenseService } from '../../core/services/expense.service';

@Component({
  selector: 'app-expenses',
  standalone: true,
  imports: [CommonModule,FormsModule,RouterLink],
  templateUrl: './expenses.component.html',
  styleUrl: './expenses.component.scss'
})
export class ExpensesComponent implements OnInit {

  travelRequestId = 0;
  expenses: any[] = [];

  expense = {
  travelRequestId: 0,
  category: '',
  amount: 0
};

  proofFile: File | null = null;

  isLoading = false;
  isSaving = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private route: ActivatedRoute,
    private expenseService: ExpenseService
  ) {}

  ngOnInit(): void {
    this.travelRequestId = Number(this.route.snapshot.paramMap.get('id'));

    if (!this.travelRequestId) {
      this.errorMessage = 'Invalid travel request id.';
      return;
    }

    this.expense.travelRequestId = this.travelRequestId;
    this.loadExpenses();
  }

  loadExpenses(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.expenseService.getExpensesByRequest(this.travelRequestId).subscribe({
      next: (response) => {
        console.log('Expenses:', response);
        this.expenses = response;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Expense load error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to load expenses.';
        this.isLoading = false;
      }
    });
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];

    if (file) {
      this.proofFile = file;
    }
  }

  submitExpense(): void {
    this.errorMessage = '';
    this.successMessage = '';

    const userId = Number(localStorage.getItem('userId'));

    if (!userId) {
      this.errorMessage = 'User ID not found. Please login again.';
      return;
    }

    if (!this.expense.amount || this.expense.amount <= 0) {
      this.errorMessage = 'Amount must be greater than 0.';
      return;
    }

    if (!this.expense.category.trim()) {
  this.errorMessage = 'Category is required.';
  return;
}

    if (!this.proofFile) {
      this.errorMessage = 'Please upload proof file.';
      return;
    }


    const formData = new FormData();

formData.append('travelRequestId', String(this.travelRequestId));
formData.append('category', this.expense.category.trim());
formData.append('amount', String(this.expense.amount));
formData.append('proofFile', this.proofFile);

    this.isSaving = true;

    this.expenseService.submitExpense(userId, formData).subscribe({
      next: () => {
        this.successMessage = 'Expense submitted successfully.';
        this.isSaving = false;
        this.resetForm();
        this.loadExpenses();
      },
      error: (error) => {
        console.error('Expense submit error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to submit expense.';
        this.isSaving = false;
      }
    });
  }

  resetForm(): void {
  this.expense = {
    travelRequestId: this.travelRequestId,
    category: '',
    amount: 0
  };

  this.proofFile = null;

  const fileInput = document.getElementById('proofFile') as HTMLInputElement;
  if (fileInput) {
    fileInput.value = '';
  }
}

  getValue(item: any, ...keys: string[]): any {
    for (const key of keys) {
      if (item[key] !== undefined && item[key] !== null && item[key] !== '') {
        return item[key];
      }
    }

    return '-';
  }

  formatDate(date: string): string {
    if (!date || date === '-') {
      return '-';
    }

    const parsedDate = new Date(date);

    if (isNaN(parsedDate.getTime())) {
      return '-';
    }

    return parsedDate.toLocaleDateString();
  }

  getStatusClass(status: string): string {
    if (!status) {
      return 'status-pending';
    }

    const value = status.toLowerCase();

    if (value.includes('approved') || value.includes('paid')) {
      return 'status-approved';
    }

    if (value.includes('rejected')) {
      return 'status-rejected';
    }

    return 'status-pending';
  }

}
