import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class DeleteService {
  private http = inject(HttpClient);
  private apiUrl = "https://localhost:7267/api/users";

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/soft-delete/${id}`);
  }
}
