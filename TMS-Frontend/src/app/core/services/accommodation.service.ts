import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AccommodationService {

  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getByTravelRequest(requestId: number) {
    return this.http.get<any[]>(
      `${this.apiUrl}/Itineraries/request/${requestId}`
    );
  }

  addAccommodation(data: any) {
    return this.http.post(
      `${this.apiUrl}/Itineraries`,
      data,
      { responseType: 'text' }
    );
  }

  deleteAccommodation(itineraryId: number) {
    return this.http.delete(
      `${this.apiUrl}/Itineraries/${itineraryId}`,
      { responseType: 'text' }
    );
  }
}
