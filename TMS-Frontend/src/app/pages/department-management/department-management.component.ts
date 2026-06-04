import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { DepartmentService } from '../../core/services/department.service';

@Component({
  selector: 'app-department-management',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './department-management.component.html',
  styleUrl: './department-management.component.scss'
})
export class DepartmentManagementComponent implements OnInit {

  departments: any[] = [];
  policies: any[] = [];

  isLoading = false;
  isSaving = false;
  errorMessage = '';
  successMessage = '';

  departmentForm = this.fb.group({
    departmentName: ['', [Validators.required, Validators.minLength(2)]],
    isActive: [true]
  });

  policyForm = this.fb.group({
    departmentId: [0, [Validators.required, Validators.min(1)]],
    maxBudget: [50000, [Validators.required, Validators.min(1)]],
    isActive: [true]
  });

  constructor(
    private departmentService: DepartmentService,
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
    this.loadDepartments();
    this.loadPolicies();
  }

  loadDepartments(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.departmentService.getDepartments().subscribe({
      next: (response) => {
        console.log('Departments:', response);
        this.departments = response;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Department load error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to load departments.';
        this.isLoading = false;
      }
    });
  }

  loadPolicies(): void {
    this.departmentService.getPolicies().subscribe({
      next: (response) => {
        console.log('Policies:', response);
        this.policies = response;
      },
      error: (error) => {
        console.error('Policy load error:', error);
      }
    });
  }

  addDepartment(): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.departmentForm.markAllAsTouched();

    if (this.departmentForm.invalid) {
      this.errorMessage = 'Please fix department form errors.';
      return;
    }

    const value = this.departmentForm.value;

    const payload = {
      departmentName: value.departmentName?.trim(),
      isActive: value.isActive
    };

    this.isSaving = true;

    this.departmentService.addDepartment(payload).subscribe({
      next: () => {
        this.successMessage = 'Department added successfully.';
        this.isSaving = false;
        this.resetDepartmentForm();
        this.loadDepartments();
      },
      error: (error) => {
        console.error('Add department error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to add department.';
        this.isSaving = false;
      }
    });
  }

  savePolicy(): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.policyForm.markAllAsTouched();

    if (this.policyForm.invalid) {
      this.errorMessage = 'Please fix policy form errors.';
      return;
    }

    const value = this.policyForm.value;

    const payload = {
      departmentId: Number(value.departmentId),
      maxBudget: Number(value.maxBudget),
      isActive: value.isActive
    };

    this.departmentService.addPolicy(payload).subscribe({
      next: () => {
        this.successMessage = 'Department policy saved successfully.';
        this.resetPolicyForm();
        this.loadPolicies();
      },
      error: (error) => {
        console.error('Policy save error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to save policy.';
      }
    });
  }

  resetDepartmentForm(): void {
    this.departmentForm.reset({
      departmentName: '',
      isActive: true
    });

    this.errorMessage = '';
  }

  resetPolicyForm(): void {
    this.policyForm.reset({
      departmentId: 0,
      maxBudget: 50000,
      isActive: true
    });

    this.errorMessage = '';
  }

  isDepartmentInvalid(controlName: string): boolean {
    const control = this.departmentForm.get(controlName);
    return !!control && control.invalid && (control.touched || control.dirty);
  }

  isPolicyInvalid(controlName: string): boolean {
    const control = this.policyForm.get(controlName);
    return !!control && control.invalid && (control.touched || control.dirty);
  }

  getDepartmentError(controlName: string): string {
    const control = this.departmentForm.get(controlName);

    if (!control || !control.errors) {
      return '';
    }

    if (control.errors['required']) {
      return 'This field is required.';
    }

    if (control.errors['minlength']) {
      return 'Minimum characters required.';
    }

    return 'Invalid value.';
  }

  getPolicyError(controlName: string): string {
    const control = this.policyForm.get(controlName);

    if (!control || !control.errors) {
      return '';
    }

    if (control.errors['required']) {
      return 'This field is required.';
    }

    if (control.errors['min']) {
      return 'Please enter/select a valid value.';
    }

    return 'Invalid value.';
  }

  getDepartmentId(item: any): number {
    return item.departmentId || item.DepartmentId || item.id;
  }

  getDepartmentName(item: any): string {
    return this.getValue(item, 'departmentName', 'DepartmentName', 'name', 'Name');
  }

  getValue(item: any, ...keys: string[]): any {
    for (const key of keys) {
      if (item[key] !== undefined && item[key] !== null && item[key] !== '') {
        return item[key];
      }
    }

    return '-';
  }

  isActive(item: any): boolean {
    return item.isActive === true || item.is_Active === true || item.IsActive === true;
  }
}