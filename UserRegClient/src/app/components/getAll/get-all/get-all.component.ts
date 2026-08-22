import { Component, inject, signal } from '@angular/core';
import { GetAllService } from '../../../services/get-all.service';
import { GetAllResponse } from '../../../models/get-all.model';

@Component({
  selector: 'app-get-all',
  imports: [],
  templateUrl: './get-all.component.html',
  styleUrl: './get-all.component.scss',
})
export class GetAllComponent {
  private service = inject(GetAllService);

  responseData = signal<GetAllResponse[] | null>(null);

  onSumbit(): void {
    this.service.getAll().subscribe({
      next: (response) => {
        this.responseData.set(response);
      },
      error: (err) => {
        alert(`Kullanıcılar listelenemedi. Hata:${err}`);
      }
    });
  }
}
