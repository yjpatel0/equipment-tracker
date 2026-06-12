import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Equipment, EquipmentDto } from '../models/equipment.model';

@Injectable({
  providedIn: 'root'
})
export class EquipmentService {
  // Base URL of the .NET Web API (update the port if your API runs elsewhere)
  private baseUrl = 'https://localhost:5001/api/equipment';

  constructor(private http: HttpClient) {}

  getAll(status?: string): Observable<Equipment[]> {
    const url = status ? `${this.baseUrl}?status=${status}` : this.baseUrl;
    return this.http.get<Equipment[]>(url);
  }

  getById(id: number): Observable<Equipment> {
    return this.http.get<Equipment>(`${this.baseUrl}/${id}`);
  }

  create(equipment: EquipmentDto): Observable<Equipment> {
    return this.http.post<Equipment>(this.baseUrl, equipment);
  }

  update(id: number, equipment: EquipmentDto): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, equipment);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
