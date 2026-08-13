import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../services/auth';
import { FormUtils } from '../../../utilitarios/utils';

@Component({
  selector: 'app-registro',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './registro.html',
  styleUrl: './registro.scss'
})
export class Registro {
  formUtils = FormUtils;
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);

  mensajeError = signal('');
  procesando = signal(false);

  registroForm: FormGroup = this.fb.group({
    nombre: ['', [Validators.required, Validators.maxLength(100)]],
    apellidos: ['', [Validators.required, Validators.maxLength(150)]],
    correo: ['', [Validators.required, Validators.email, Validators.maxLength(254)]],
    telefono: ['', [Validators.maxLength(25)]],
    password: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(100)]]
  });

  onRegistrar(): void {
    if (this.registroForm.invalid) {
      this.registroForm.markAllAsTouched();
      return;
    }

    this.mensajeError.set('');
    this.procesando.set(true);

    this.auth.registro(this.registroForm.value).subscribe({
      next: () => {
        this.procesando.set(false);
        this.router.navigateByUrl('/tienda');
      },
      error: (err) => {
        this.procesando.set(false);
        this.mensajeError.set(FormUtils.extraerMensajeError(err));
      }
    });
  }
}
