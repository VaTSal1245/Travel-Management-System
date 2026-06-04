import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TravelRequestService } from '../../core/services/travel-request.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-request-details',
  standalone: true,
  imports: [CommonModule,RouterLink],
  templateUrl: './request-details.component.html',
  styleUrl: './request-details.component.scss'
})
export class RequestDetailsComponent implements OnInit {

  requestId = 0;
  request: any = null;

  isLoading = false;
  errorMessage = '';

  role = localStorage.getItem('role') || '';

  constructor(
    private route: ActivatedRoute,
    private travelRequestService: TravelRequestService
  ) {}

  ngOnInit(): void {
    this.requestId = Number(this.route.snapshot.paramMap.get('id'));

    if (!this.requestId) {
      this.errorMessage = 'Invalid request id.';
      return;
    }

    this.loadRequestDetails();
  }

  loadRequestDetails(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.travelRequestService.getRequestById(this.requestId).subscribe({
      next: (response) => {
        console.log('Request details:', response);
        this.request = response;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading request details:', error);
        this.errorMessage = 'Unable to load request details.';
        this.isLoading = false;
      }
    });
  }

  getValue(...keys: string[]): any {
    for (const key of keys) {
      if (this.request && this.request[key] !== undefined && this.request[key] !== null) {
        return this.request[key];
      }
    }

    return '-';
  }

  formatDate(date: string): string {
    if (!date) {
      return '-';
    }

    return new Date(date).toLocaleDateString();
  }

  getStatus(): string {
    return this.getValue('status', 'Status');
  }

  getStatusClass(): string {
    const status = this.getStatus()?.toLowerCase();

    if (status.includes('approved')) {
      return 'status-approved';
    }

    if (status.includes('pending') || status.includes('submitted')) {
      return 'status-pending';
    }

    if (status.includes('rejected')) {
      return 'status-rejected';
    }

    return 'status-draft';
  }

  isPolicyViolation(): boolean {
    return this.getValue('isPolicyViolation', 'is_Policy_Violation', 'IsPolicyViolation') === true;
  }

  canAccessExpenses(): boolean {
    const status = this.getStatus()?.toLowerCase();
    return (this.role === 'Employee' || this.role === 'Manager') && status.includes('approved');
  }

  canAccessItinerary(): boolean {
    const status = this.getStatus()?.toLowerCase();
    return status.includes('approved');
  }

}
