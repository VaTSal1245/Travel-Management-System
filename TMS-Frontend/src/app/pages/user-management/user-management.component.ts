import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { UserService } from '../../core/services/user.service';

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './user-management.component.html',
  styleUrl: './user-management.component.scss'
})
export class UserManagementComponent implements OnInit {

  users: any[] = [];
  roles: any[] = [];
  departments: any[] = [];

  isLoading = false;
  isSaving = false;
  errorMessage = '';
  successMessage = '';

  currentUserId = Number(localStorage.getItem('userId'));

  userForm = this.fb.group({
    firstName: ['', [Validators.required, Validators.minLength(2)]],
    lastName: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    phoneNumber: ['', [Validators.pattern('^[0-9]{10}$')]],
    roleId: [0, [Validators.required, Validators.min(1)]],
    departmentId: [0]
  });

  constructor(
    private userService: UserService,
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
    this.loadUsers();
    this.loadRoles();
    this.loadDepartments();
  }

  loadUsers(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.userService.getUsers().subscribe({
      next: (response) => {
        this.users = response;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Users load error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to load users.';
        this.isLoading = false;
      }
    });
  }

  loadRoles(): void {
    this.userService.getRoles().subscribe({
      next: (response) => {
        this.roles = response;
      },
      error: (error) => {
        console.error('Roles load error:', error);
      }
    });
  }

  loadDepartments(): void {
    this.userService.getDepartments().subscribe({
      next: (response) => {
        this.departments = response;
      },
      error: (error) => {
        console.error('Departments load error:', error);
      }
    });
  }

  addUser(): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.userForm.markAllAsTouched();

    if (this.userForm.invalid) {
      this.errorMessage = 'Please fix the validation errors below.';
      return;
    }

    const value = this.userForm.value;

    const payload = {
      firstName: value.firstName?.trim(),
      lastName: value.lastName?.trim(),
      email: value.email?.trim(),
      password: value.password,
      phoneNumber: value.phoneNumber?.trim(),
      roleId: Number(value.roleId),
      departmentId: Number(value.departmentId)
    };

    this.isSaving = true;

    this.userService.addUser(payload).subscribe({
      next: () => {
        this.successMessage = 'User added successfully.';
        this.isSaving = false;
        this.resetForm();
        this.loadUsers();
      },
      error: (error) => {
        console.error('Add user error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to add user.';
        this.isSaving = false;
      }
    });
  }

  changeStatus(item: any): void {
    const userId = this.getUserId(item);

    if (!userId) {
      this.errorMessage = 'User ID not found.';
      return;
    }

    if (this.isCurrentUser(item)) {
      this.errorMessage = 'You cannot deactivate your own admin account.';
      return;
    }

    this.userService.changeStatus(userId).subscribe({
      next: () => {
        this.successMessage = 'User status updated successfully.';
        this.loadUsers();
      },
      error: (error) => {
        console.error('Change status error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to update user status.';
      }
    });
  }

  resetForm(): void {
    this.userForm.reset({
      firstName: '',
      lastName: '',
      email: '',
      password: '',
      phoneNumber: '',
      roleId: 0,
      departmentId: 0
    });

    this.errorMessage = '';
  }

  isInvalid(controlName: string): boolean {
    const control = this.userForm.get(controlName);
    return !!control && control.invalid && (control.touched || control.dirty);
  }

  getErrorMessage(controlName: string): string {
    const control = this.userForm.get(controlName);

    if (!control || !control.errors) {
      return '';
    }

    if (control.errors['required']) {
      return 'This field is required.';
    }

    if (control.errors['email']) {
      return 'Please enter a valid email.';
    }

    if (control.errors['minlength']) {
      return 'Minimum characters required.';
    }

    if (control.errors['min']) {
      return 'Please select a value.';
    }

    if (control.errors['pattern']) {
      return 'Phone number must be 10 digits.';
    }

    return 'Invalid value.';
  }

  getUserId(item: any): number {
    return item.userId || item.UserId || item.id;
  }

  getValue(item: any, ...keys: string[]): any {
    for (const key of keys) {
      if (item[key] !== undefined && item[key] !== null && item[key] !== '') {
        return item[key];
      }
    }

    return '-';
  }

  getRoleId(role: any): number {
    return role.roleId || role.RoleId || role.id;
  }

  getRoleName(role: any): string {
    return role.roleName || role.role_Name || role.RoleName || role.Role_Name || role.name || role.Name;
  }

  getDepartmentId(department: any): number {
    return department.departmentId || department.DepartmentId || department.id;
  }

  getDepartmentName(department: any): string {
    return department.departmentName || department.DepartmentName || department.name || department.Name;
  }

  isActive(item: any): boolean {
    return item.isActive === true || item.is_Active === true || item.IsActive === true;
  }

  isCurrentUser(item: any): boolean {
    return this.getUserId(item) === this.currentUserId;
  }
}