import { Component, inject } from '@angular/core';
import { DeleteService } from '../../../services/delete.service';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-soft-delete',
  imports: [ReactiveFormsModule],
  templateUrl: './soft-delete.component.html',
  styleUrl: './soft-delete.component.scss',
})
export class SoftDeleteComponent {
  private service = inject(DeleteService);
  private fb = inject(FormBuilder);

  deleteForm = this.fb.group({
    id: ["", [Validators.required]]
  });

  onSumbit(): void {
    if(this.deleteForm.valid){
      const id = this.deleteForm.value.id;
      this.service.delete(id!).subscribe({
        next: () => {
          alert("Silme işlemi başarılı");
        },
        error: (err) => {
          console.log("Silme başarısız:", err);          
        }
      });
    }
  }
}
