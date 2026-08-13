import { Component, CUSTOM_ELEMENTS_SCHEMA, inject, OnInit, signal } from '@angular/core';
import { ColComponent } from '@coreui/angular';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { FormUtils } from '../../../utilitarios/utils';
import { ClientesService } from '../../../services/clientes';
import { ICliente } from '../../../model/ICliente';

@Component({
  selector: 'app-clientes-admin',
  standalone: true,
  imports: [ColComponent, ReactiveFormsModule, FormsModule],
  templateUrl: './clientes.html',
  styleUrl: './clientes.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class ClientesAdmin implements OnInit {
  formUtils = FormUtils;
  private fb = inject(FormBuilder);

  clientesService = inject(ClientesService);

  registros = signal<ICliente[]>([]);
  filtro = '';
  editando = signal(false);
  mensajeError = signal('');

  myFormulario: FormGroup = this.fb.group({
    clienteId: [0],
    nombre: ['', [Validators.required, Validators.maxLength(100)]],
    apellidos: ['', [Validators.required, Validators.maxLength(150)]],
    correo: ['', [Validators.required, Validators.email, Validators.maxLength(254)]],
    telefono: ['', [Validators.maxLength(25)]],
    activo: [true]
  });

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.clientesService.listar().subscribe({
      next: (data) => this.registros.set(data),
      error: (err) => console.error('Error al cargar clientes:', err)
    });
  }

  buscar(): void {
    if (!this.filtro.trim()) {
      this.cargar();
      return;
    }
    this.clientesService.buscar(this.filtro.trim()).subscribe({
      next: (data) => this.registros.set(data),
      error: (err) => console.error('Error al buscar clientes:', err)
    });
  }

  onGuardar(): void {
    if (this.myFormulario.invalid) {
      this.myFormulario.markAllAsTouched();
      return;
    }

    this.mensajeError.set('');
    const valor = this.myFormulario.value;

    this.clientesService.modificar(valor.clienteId, valor).subscribe({
      next: () => {
        this.cancelarEdicion();
        this.cargar();
      },
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  editar(cliente: ICliente): void {
    this.editando.set(true);
    this.myFormulario.patchValue(cliente);
  }

  cancelarEdicion(): void {
    this.editando.set(false);
    this.myFormulario.reset({ clienteId: 0, activo: true });
  }
}
