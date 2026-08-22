import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { GetAllResponse } from '../models/get-all.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class GetAllService {
  private http = inject(HttpClient);
  private apiUrl = "https://localhost:7267/api/users";

  getAll(): Observable<GetAllResponse[]> {
    return this.http.get<GetAllResponse[]>(`${this.apiUrl}/all`);
  }
}
