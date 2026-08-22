import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { UpdateRequest } from '../models/update.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class UpdateService {
  private http = inject(HttpClient);
  private apiUrl = "https://localhost:7267/api/users";

  update(data: UpdateRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/update`, data);
  }
}
