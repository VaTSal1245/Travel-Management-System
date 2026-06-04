import { Component, OnInit } from '@angular/core';
import { AuditLogService } from '../../core/services/audit-log.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-audit-logs',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './audit-logs.component.html',
  styleUrl: './audit-logs.component.scss'
})
export class AuditLogsComponent implements OnInit {

  logs: any[] = [];

  isLoading = false;
  errorMessage = '';

  constructor(private auditLogService: AuditLogService) {}

  ngOnInit(): void {
    this.loadAuditLogs();
  }

  loadAuditLogs(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.auditLogService.getAuditLogs().subscribe({
      next: (response) => {
        console.log('Audit logs:', response);
        this.logs = response;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Audit logs load error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to load audit logs.';
        this.isLoading = false;
      }
    });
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

    return parsedDate.toLocaleString();
  }

}
