import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../services/auth';
import { FormUtils } from '../../../utilitarios/utils';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login {
  formUtils = FormUtils;
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);

  mensajeError = signal('');
  procesando = signal(false);

  loginForm: FormGroup = this.fb.group({
    correo: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });

  onIngresar(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.mensajeError.set('');
    this.procesando.set(true);

    this.auth.login(this.loginForm.value).subscribe({
      next: (sesion) => {
        this.procesando.set(false);
        this.router.navigateByUrl(sesion.rol === 'Admin' ? '/admin/productos' : '/tienda');
      },
      error: (err) => {
        this.procesando.set(false);
        this.mensajeError.set(FormUtils.extraerMensajeError(err));
      }
    });
  }
}
