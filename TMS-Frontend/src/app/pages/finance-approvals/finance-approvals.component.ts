import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TravelRequestService } from '../../core/services/travel-request.service';

@Component({
  selector: 'app-finance-approvals',
  standalone: true,
  imports: [CommonModule,RouterLink],
  templateUrl: './finance-approvals.component.html',
  styleUrl: './finance-approvals.component.scss'
})
export class FinanceApprovalsComponent implements OnInit {

  approvals: any[] = [];

  isLoading = false;
  errorMessage = '';
  successMessage = '';
  actionLoadingId: number | null = null;

  constructor(private travelRequestService: TravelRequestService) {}

  ngOnInit(): void {
    this.loadPendingRequests();
  }

  loadPendingRequests(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.travelRequestService.getFinancePendingRequests().subscribe({
      next: (response) => {
        console.log('Pending finance requests:', response);
        this.approvals = response;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading finance pending requests:', error);
        console.error('Backend error body:', error.error);
        this.errorMessage = 'Unable to load finance pending requests.';
        this.isLoading = false;
      }
    });
  }

  getRequestId(item: any): number {
    return item.travelRequestId || item.travelRequestID || item.travel_Request_Id || item.requestId || item.id;
  }

  approve(item: any): void {
    const requestId = this.getRequestId(item);
    const financeUserId = Number(localStorage.getItem('userId'));

    if (!financeUserId) {
      this.errorMessage = 'Finance user ID not found. Please login again.';
      return;
    }

    this.actionLoadingId = requestId;
    this.errorMessage = '';
    this.successMessage = '';

    this.travelRequestService.financeApproveRequest(requestId, financeUserId).subscribe({
      next: () => {
        this.successMessage = 'Request approved successfully.';
        this.actionLoadingId = null;
        this.loadPendingRequests();
      },
      error: (error) => {
        console.error('Finance approve error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to approve request.';
        this.actionLoadingId = null;
      }
    });
  }

  reject(item: any): void {
    const requestId = this.getRequestId(item);
    const financeUserId = Number(localStorage.getItem('userId'));

    if (!financeUserId) {
      this.errorMessage = 'Finance user ID not found. Please login again.';
      return;
    }

    this.actionLoadingId = requestId;
    this.errorMessage = '';
    this.successMessage = '';

    this.travelRequestService.financeRejectRequest(requestId, financeUserId).subscribe({
      next: () => {
        this.successMessage = 'Request rejected successfully.';
        this.actionLoadingId = null;
        this.loadPendingRequests();
      },
      error: (error) => {
        console.error('Finance reject error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to reject request.';
        this.actionLoadingId = null;
      }
    });
  }

  formatDate(date: string): string {
    if (!date) {
      return '-';
    }

    return new Date(date).toLocaleDateString();
  }

  getValue(item: any, ...keys: string[]): any {
    for (const key of keys) {
      if (item[key] !== undefined && item[key] !== null) {
        return item[key];
      }
    }

    return '-';
  }

}
