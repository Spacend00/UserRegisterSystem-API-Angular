import { Component, inject } from '@angular/core';
import { RegisterService } from '../../../services/auth/register.service';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RegisterRequest } from '../../../models/auth/register.model';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss',
})
export class RegisterComponent {
  private service = inject(RegisterService);
  private fb = inject(FormBuilder);

  registerForm = this.fb.group({
    firstName: ["", [Validators.required]],
    lastName: ["", [Validators.required]],
    email: ["", [Validators.required, Validators.email]],
    password: ["", [Validators.required, Validators.minLength(8)]]
  });

  onSumbit(): void {
    if(this.registerForm.valid){
      const requestData: RegisterRequest = this.registerForm.value as RegisterRequest;

      this.service.register(requestData).subscribe({
        next: (response) => {
          console.log("Kayıt başarılı! Dönen yanıt:", response);
          alert("Kayıt başarıyla tamamlandı.");          
        },
        error: (err) => {
          console.log("KAyıt başarısız.", err);          
        }
      });
    }
  }
}
