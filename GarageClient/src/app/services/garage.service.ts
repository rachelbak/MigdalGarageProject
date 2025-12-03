import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Garage } from '../models/garage.interface';
import { SaveResponse } from '../models/save-response.interface';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class GarageService {
  private apiUrl = `${environment.apiUrl}/Garage`;

  constructor(private http: HttpClient) {}

  /**
   * Fetches all garages stored in the database
   */
  getGarages(): Observable<Garage[]> {
    return this.http.get<Garage[]>(this.apiUrl);
  }

  /**
   * Fetches data from the Government API (via our server proxy)
   */
  getGovGarages(): Observable<Garage[]> {
    return this.http.get<Garage[]>(`${this.apiUrl}/gov-data`);
  }

  /**
   * Sends new garages to be saved in the database
   */
  addGarages(garages: Garage[]): Observable<SaveResponse> {
    return this.http.post<SaveResponse>(this.apiUrl, garages);
  }
}