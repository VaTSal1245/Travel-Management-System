import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AccommodationService } from '../../core/services/accommodation.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-itinerary',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './itinerary.component.html',
  styleUrl: './itinerary.component.scss'
})
export class ItineraryComponent implements OnInit {

  requestId = 0;
  accommodations: any[] = [];

  accommodation = {
    travelRequestId: 0,
    title: '',
    location: '',
    dateTime: '',
    notes: ''
  };

  isLoading = false;
  isSaving = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private route: ActivatedRoute,
    private accommodationService: AccommodationService
  ) {}

  ngOnInit(): void {
    this.requestId = Number(this.route.snapshot.paramMap.get('id'));

    if (!this.requestId) {
      this.errorMessage = 'Invalid request id.';
      return;
    }

    this.accommodation.travelRequestId = this.requestId;
    this.loadAccommodations();
  }

  loadAccommodations(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.accommodationService.getByTravelRequest(this.requestId).subscribe({
      next: (response) => {
        console.log('Accommodations:', response);
        this.accommodations = response;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Itinerary load error:', error);
        this.errorMessage = 'Unable to load itinerary details.';
        this.isLoading = false;
      }
    });
  }

  addAccommodation(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (
      !this.accommodation.title ||
      !this.accommodation.location ||
      !this.accommodation.dateTime
    ) {
      this.errorMessage = 'Please fill title, location, and date/time.';
      return;
    }

    this.isSaving = true;

    const payload = {
      travelRequestId: this.requestId,
      title: this.accommodation.title,
      location: this.accommodation.location,
      dateTime: this.accommodation.dateTime,
      notes: this.accommodation.notes
    };

    this.accommodationService.addAccommodation(payload).subscribe({
      next: () => {
        this.successMessage = 'Itinerary added successfully.';
        this.isSaving = false;
        this.resetForm();
        this.loadAccommodations();
      },
      error: (error) => {
        console.error('Itinerary add error:', error);
        console.error('Backend error:', error.error);
        this.errorMessage = 'Unable to add itinerary.';
        this.isSaving = false;
      }
    });
  }

  deleteAccommodation(item: any): void {
    const itineraryId =
      item.itineraryId ||
      item.itineraryID ||
      item.itinerary_Id ||
      item.id;

    if (!itineraryId) {
      this.errorMessage = 'Itinerary ID not found.';
      return;
    }

    if (!confirm('Are you sure you want to delete this itinerary?')) {
      return;
    }

    this.accommodationService.deleteAccommodation(itineraryId).subscribe({
      next: () => {
        this.successMessage = 'Itinerary deleted successfully.';
        this.loadAccommodations();
      },
      error: (error) => {
        console.error('Itinerary delete error:', error);
        this.errorMessage = 'Unable to delete itinerary.';
      }
    });
  }

  resetForm(): void {
    this.accommodation = {
      travelRequestId: this.requestId,
      title: '',
      location: '',
      dateTime: '',
      notes: ''
    };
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
