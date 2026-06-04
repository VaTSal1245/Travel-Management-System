import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuditLogService } from '../../core/services/audit-log.service';
import { DepartmentService } from '../../core/services/department.service';
import { ExpenseService } from '../../core/services/expense.service';
import { TravelRequestService } from '../../core/services/travel-request.service';
import { UserService } from '../../core/services/user.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule,FormsModule,RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {

  role = localStorage.getItem('role') || '';
  userId = Number(localStorage.getItem('userId'));

  stats = {
    totalRequests: 0,
    approvedRequests: 0,
    pendingRequests: 0,
    rejectedRequests: 0,
    pendingApprovals: 0,
    pendingExpenses: 0,
    totalUsers: 0,
    totalDepartments: 0,
    auditLogs: 0
  };

  recentRequests: any[] = [];
  recentAuditLogs: any[] = [];

  isLoading = false;
  errorMessage = '';

  constructor(
    private travelRequestService: TravelRequestService,
    private expenseService: ExpenseService,
    private userService: UserService,
    private departmentService: DepartmentService,
    private auditLogService: AuditLogService
  ) {}

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.isLoading = true;
    this.errorMessage = '';

    if (this.role === 'Admin') {
      this.loadAdminDashboard();
    } else if (this.role === 'Finance') {
      this.loadFinanceDashboard();
    } else if (this.role === 'Manager') {
      this.loadManagerDashboard();
    } else {
      this.loadEmployeeDashboard();
    }
  }

  loadEmployeeDashboard(): void {
    this.travelRequestService.getMyRequests(this.userId).subscribe({
      next: (response) => {
        this.recentRequests = response.slice(0, 5);
        this.calculateRequestStats(response);
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Employee dashboard error:', error);
        this.errorMessage = 'Unable to load dashboard data.';
        this.isLoading = false;
      }
    });
  }

  loadManagerDashboard(): void {
    this.travelRequestService.getMyRequests(this.userId).subscribe({
      next: (requests) => {
        this.recentRequests = requests.slice(0, 5);
        this.calculateRequestStats(requests);

        const managerId = Number(localStorage.getItem('managerId') || localStorage.getItem('userId'));

        this.travelRequestService.getManagerPendingRequests(managerId).subscribe({
          next: (pending) => {
            this.stats.pendingApprovals = pending.length;
            this.isLoading = false;
          },
          error: () => {
            this.stats.pendingApprovals = 0;
            this.isLoading = false;
          }
        });
      },
      error: (error) => {
        console.error('Manager dashboard error:', error);
        this.errorMessage = 'Unable to load dashboard data.';
        this.isLoading = false;
      }
    });
  }

  loadFinanceDashboard(): void {
    this.travelRequestService.getFinancePendingRequests().subscribe({
      next: (pendingRequests) => {
        this.stats.pendingApprovals = pendingRequests.length;

        this.expenseService.getPendingExpenses().subscribe({
          next: (pendingExpenses) => {
            this.stats.pendingExpenses = pendingExpenses.length;
            this.isLoading = false;
          },
          error: () => {
            this.stats.pendingExpenses = 0;
            this.isLoading = false;
          }
        });
      },
      error: (error) => {
        console.error('Finance dashboard error:', error);
        this.errorMessage = 'Unable to load dashboard data.';
        this.isLoading = false;
      }
    });
  }

  loadAdminDashboard(): void {
    this.userService.getUsers().subscribe({
      next: (users) => {
        this.stats.totalUsers = users.length;

        this.departmentService.getDepartments().subscribe({
          next: (departments) => {
            this.stats.totalDepartments = departments.length;

            this.auditLogService.getAuditLogs().subscribe({
              next: (logs) => {
                this.stats.auditLogs = logs.length;
                this.recentAuditLogs = logs.slice(0, 5);
                this.isLoading = false;
              },
              error: () => {
                this.stats.auditLogs = 0;
                this.isLoading = false;
              }
            });
          },
          error: () => {
            this.stats.totalDepartments = 0;
            this.isLoading = false;
          }
        });
      },
      error: (error) => {
        console.error('Admin dashboard error:', error);
        this.errorMessage = 'Unable to load dashboard data.';
        this.isLoading = false;
      }
    });
  }

  calculateRequestStats(requests: any[]): void {
    this.stats.totalRequests = requests.length;

    this.stats.approvedRequests = requests.filter(x =>
      this.getValue(x, 'status', 'Status').toLowerCase().includes('approved')
    ).length;

    this.stats.pendingRequests = requests.filter(x => {
      const status = this.getValue(x, 'status', 'Status').toLowerCase();
      return status.includes('pending') || status.includes('submitted');
    }).length;

    this.stats.rejectedRequests = requests.filter(x =>
      this.getValue(x, 'status', 'Status').toLowerCase().includes('rejected')
    ).length;
  }

  getValue(item: any, ...keys: string[]): any {
    for (const key of keys) {
      if (item && item[key] !== undefined && item[key] !== null && item[key] !== '') {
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
    if (!status || status === '-') {
      return 'status-draft';
    }

    const value = status.toLowerCase();

    if (value.includes('approved') || value.includes('reimbursed') || value.includes('paid')) {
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

  canShow(allowedRoles: string[]): boolean {
    return allowedRoles.includes(this.role);
  }

}
