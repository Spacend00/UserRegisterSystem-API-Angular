import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { UpdateService } from '../../../services/update.service';
import { UpdateRequest } from '../../../models/update.model';

@Component({
  selector: 'app-update',
  imports: [ReactiveFormsModule],
  templateUrl: './update.component.html',
  styleUrl: './update.component.scss',
})
export class UpdateComponent {
  private fb = inject(FormBuilder);
  private service = inject(UpdateService);

  updateBody = this.fb.group({
    id: ["", [Validators.required]],
    firstName: [null],
    lastName: [null],
    email: [null, [Validators.email]]
  });

  onSumbit(): void {
    if(this.updateBody.valid){
      const updateData: UpdateRequest = this.updateBody.value as UpdateRequest;

      this.service.update(updateData).subscribe({
        next: () => {
          alert("Güncelleme başarılı.");
        },
        error: (err) => {
          alert(`Güncelleme başarısız. Hata: ${err}`);
        }
      });
    }
  }
}
