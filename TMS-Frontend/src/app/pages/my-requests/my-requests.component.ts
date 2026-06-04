import { Component, OnInit } from '@angular/core';
import { TravelRequestService } from '../../core/services/travel-request.service';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-my-requests',
  standalone: true,
  imports: [CommonModule,RouterLink],
  templateUrl: './my-requests.component.html',
  styleUrl: './my-requests.component.scss'
})
export class MyRequestsComponent implements OnInit {

  requests: any[] = [];
  isLoading = false;
  errorMessage = '';

  constructor(private travelRequestService: TravelRequestService) {}

  ngOnInit(): void {
    this.loadMyRequests();
  }

  loadMyRequests(): void {
  this.isLoading = true;
  this.errorMessage = '';

  const userId = Number(localStorage.getItem('userId'));

  if (!userId) {
    this.errorMessage = 'User ID not found. Please login again.';
    this.isLoading = false;
    return;
  }

  this.travelRequestService.getMyRequests(userId).subscribe({
    next: (response) => {
      console.log('My requests:', response);
      this.requests = response;
      this.isLoading = false;
    },
    error: (error) => {
      console.error('Error loading requests:', error);
      this.errorMessage = 'Unable to load travel requests.';
      this.isLoading = false;
    }
  });
}

  getStatusClass(status: string): string {
    if (!status) {
      return 'status-draft';
    }

    const value = status.toLowerCase();

    if (value.includes('approved')) {
      return 'status-approved';
    }

    if (value.includes('pending') || value.includes('submitted')) {
      return 'status-pending';
    }

    if (value.includes('rejected')) {
      return 'status-rejected';
    }

    return 'status-draft';
  }

  getPolicyText(item: any): string {
    return item.is_Policy_Violation || item.isPolicyViolation ? 'Violation' : 'OK';
  }

  formatDate(date: string): string {
    if (!date) {
      return '-';
    }

    return new Date(date).toLocaleDateString();
  }
  
}
