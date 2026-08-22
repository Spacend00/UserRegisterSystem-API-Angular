import { Component, inject } from '@angular/core';
import { LoginService } from '../../services/auth/login.service';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LoginRequest } from '../../models/auth/login.model';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  private service = inject(LoginService);
  private fb = inject(FormBuilder)

  loginForm = this.fb.group({
    email: ["", [Validators.required, Validators.email]],
    password: ["", [Validators.required, Validators.minLength(8)]]
  });

  onSumbit(): void {
    if(this.loginForm.valid){
      const loginData: LoginRequest = this.loginForm.value as LoginRequest;

      this.service.login(loginData).subscribe({
        next: (response) => {
          alert(`Giriş başarılı. Token:${response.token}`)
        },
        error: (err) => {
          alert(`Giriş yapılamadı. Hata: ${err}`);
        }
      });
    }      
  }
}
