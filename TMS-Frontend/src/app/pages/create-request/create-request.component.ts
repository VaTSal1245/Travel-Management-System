import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { TravelRequestService } from '../../core/services/travel-request.service';
import { CommonModule } from '@angular/common';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';

@Component({
  selector: 'app-create-request',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './create-request.component.html',
  styleUrl: './create-request.component.scss'
})
export class CreateRequestComponent implements OnInit {
  isLoading = false;
  successMessage = '';
  errorMessage = '';
  isPolicyViolation = false;
  requestId: number | null = null;
  isEditMode = false;

  travelRequestForm = this.fb.group(
    {
      destination: ['', [Validators.required, Validators.minLength(2)]],
      purpose: ['', [Validators.required, Validators.minLength(3)]],
      start_Date: ['', [Validators.required, this.noPastDateValidator]],
      end_Date: ['', [Validators.required]],
      estimated_Budget: [null as number | null, [Validators.required, Validators.min(1)]]
    },
    {
      validators: this.endDateAfterStartDateValidator
    }
  );

  constructor(
    private fb: FormBuilder,
    private travelRequestService: TravelRequestService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.travelRequestForm.get('estimated_Budget')?.valueChanges.subscribe(() => {
      this.checkPolicy();
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.requestId = Number(id);
      this.isEditMode = true;
      this.loadDraft(this.requestId);
    }
  }

  loadDraft(requestId: number): void {
  this.isLoading = true;
  this.errorMessage = '';

  this.travelRequestService.getRequestById(requestId).subscribe({
    next: (response) => {
      console.log('Draft data:', response);

      this.travelRequestForm.patchValue({
        destination: response.destination || response.Destination,
        purpose: response.purpose || response.Purpose,
        start_Date: this.formatDateForInput(response.startDate || response.start_Date || response.StartDate),
        end_Date: this.formatDateForInput(response.endDate || response.end_Date || response.EndDate),
        estimated_Budget: response.estimatedBudget || response.estimated_Budget || response.EstimatedBudget
      });

      this.checkPolicy();
      this.isLoading = false;
    },
    error: (error) => {
      console.error('Error loading draft:', error);
      this.errorMessage = 'Unable to load draft.';
      this.isLoading = false;
    }
  });
}
formatDateForInput(date: string): string {
  if (!date) {
    return '';
  }

  return new Date(date).toISOString().split('T')[0];
}
  noPastDateValidator(control: AbstractControl): ValidationErrors | null {
    if (!control.value) {
      return null;
    }

    const selectedDate = new Date(control.value);
    const today = new Date();

    selectedDate.setHours(0, 0, 0, 0);
    today.setHours(0, 0, 0, 0);

    if (selectedDate < today) {
      return { pastDate: true };
    }

    return null;
  }

  endDateAfterStartDateValidator(control: AbstractControl): ValidationErrors | null {
    const startDate = control.get('start_Date')?.value;
    const endDate = control.get('end_Date')?.value;

    if (!startDate || !endDate) {
      return null;
    }

    const start = new Date(startDate);
    const end = new Date(endDate);

    if (end < start) {
      return { endDateBeforeStartDate: true };
    }

    return null;
  }

  checkPolicy(): void {
    const budget = Number(this.travelRequestForm.get('estimated_Budget')?.value || 0);
    this.isPolicyViolation = budget > 50000;
  }

  getControl(controlName: string): AbstractControl | null {
    return this.travelRequestForm.get(controlName);
  }

  isInvalid(controlName: string): boolean {
    const control = this.getControl(controlName);
    return !!(control && control.invalid && (control.touched || control.dirty));
  }

  getErrorMessage(controlName: string): string {
    const control = this.getControl(controlName);

    if (!control || !control.errors) {
      return '';
    }

    if (control.errors['required']) {
      return 'This field is required.';
    }

    if (control.errors['minlength']) {
      return `Minimum ${control.errors['minlength'].requiredLength} characters required.`;
    }

    if (control.errors['min']) {
      return 'Value must be greater than 0.';
    }

    if (control.errors['pastDate']) {
      return 'Start date cannot be in the past.';
    }

    return 'Invalid value.';
  }

  hasDateRangeError(): boolean {
    return !!(
      this.travelRequestForm.errors?.['endDateBeforeStartDate'] &&
      this.getControl('end_Date')?.touched
    );
  }

  buildPayload(): any {
    const formValue = this.travelRequestForm.value;

    return {
      destination: formValue.destination?.trim(),
      purpose: formValue.purpose?.trim(),
      startDate: formValue.start_Date,
      endDate: formValue.end_Date,
      estimatedBudget: Number(formValue.estimated_Budget),
      isPolicyViolation: this.isPolicyViolation
    };
  }

  saveDraft(): void {
    this.submitForm('draft');
  }

  submitRequest(): void {
    this.submitForm('submit');
  }

  submitForm(action: 'draft' | 'submit'): void {
    this.successMessage = '';
    this.errorMessage = '';

    this.travelRequestForm.markAllAsTouched();

    if (this.travelRequestForm.invalid) {
      this.errorMessage = 'Please fix the validation errors below.';
      return;
    }

    const userId = Number(localStorage.getItem('userId'));

    if (!userId) {
      this.errorMessage = 'User ID not found. Please login again.';
      return;
    }

    this.isLoading = true;

    const request$ =
      action === 'draft'
        ? this.travelRequestService.saveDraft(userId, this.buildPayload())
        : this.travelRequestService.submitRequest(userId, this.buildPayload());

    request$.subscribe({
      next: () => {
        this.successMessage =
          action === 'draft'
            ? 'Travel request saved as draft.'
            : 'Travel request submitted successfully.';

        this.isLoading = false;

        setTimeout(() => {
          this.router.navigate(['/my-requests']);
        }, 800);
      },
      error: (error) => {
        console.error('Travel request error:', error);
        console.error('Backend error body:', error.error);

        this.errorMessage =
          typeof error.error === 'string'
            ? error.error
            : action === 'draft'
              ? 'Unable to save draft. Please try again.'
              : 'Unable to submit travel request. Please try again.';

        this.isLoading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/my-requests']);
  }
}
