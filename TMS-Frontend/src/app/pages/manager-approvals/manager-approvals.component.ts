import { Component, OnInit } from '@angular/core';
import { TravelRequestService } from '../../core/services/travel-request.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-manager-approvals',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './manager-approvals.component.html',
  styleUrl: './manager-approvals.component.scss'
})
export class ManagerApprovalsComponent implements OnInit {

  approvals: any[] = [];
  comments: { [key: number]: string } = {};

  isLoading = false;
  errorMessage = '';
  successMessage = '';
  actionLoadingId: number | null = null;

  constructor(private travelRequestService: TravelRequestService) { }

  ngOnInit(): void {
    this.loadPendingRequests();
  }

  loadPendingRequests(): void {
  this.isLoading = true;
  this.errorMessage = '';
  this.successMessage = '';

  const managerId = Number(localStorage.getItem('managerId') || localStorage.getItem('userId'));

  if (!managerId) {
    this.errorMessage = 'Manager ID not found. Please login again.';
    this.isLoading = false;
    return;
  }

  this.travelRequestService.getManagerPendingRequests(managerId).subscribe({
    next: (response) => {
      console.log('Pending manager requests:', response);
      this.approvals = response;
      this.isLoading = false;
    },
    error: (error) => {
      console.error('Error loading pending requests:', error);
      console.error('Backend error body:', error.error);
      this.errorMessage = 'Unable to load pending requests.';
      this.isLoading = false;
    }
  });
}

  getRequestId(item: any): number {
    return item.travelRequestId || item.travelRequestID || item.travel_Request_Id || item.id;
  }

  approve(item: any): void {
  const requestId = this.getRequestId(item);
  const managerId = Number(localStorage.getItem('managerId') || localStorage.getItem('userId'));

  if (!managerId) {
    this.errorMessage = 'Manager ID not found. Please login again.';
    return;
  }

  this.actionLoadingId = requestId;
  this.errorMessage = '';
  this.successMessage = '';

  this.travelRequestService.managerApproveRequest(requestId, managerId).subscribe({
    next: () => {
      this.successMessage = 'Request approved successfully.';
      this.actionLoadingId = null;
      this.loadPendingRequests();
    },
    error: (error) => {
      console.error('Approve error:', error);
      console.error('Backend error:', error.error);
      this.errorMessage = 'Unable to approve request.';
      this.actionLoadingId = null;
    }
  });
}

  reject(item: any): void {
  const requestId = this.getRequestId(item);
  const managerId = Number(localStorage.getItem('managerId') || localStorage.getItem('userId'));

  if (!managerId) {
    this.errorMessage = 'Manager ID not found. Please login again.';
    return;
  }

  this.actionLoadingId = requestId;
  this.errorMessage = '';
  this.successMessage = '';

  this.travelRequestService.managerRejectRequest(requestId, managerId).subscribe({
    next: () => {
      this.successMessage = 'Request rejected successfully.';
      this.actionLoadingId = null;
      this.loadPendingRequests();
    },
    error: (error) => {
      console.error('Reject error:', error);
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
