import { Component, CUSTOM_ELEMENTS_SCHEMA, inject, OnInit, signal } from '@angular/core';
import { ColComponent } from '@coreui/angular';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { FormUtils } from '../../../utilitarios/utils';
import { CategoriasService } from '../../../services/categorias';
import { ICategoria } from '../../../model/ICategoria';

@Component({
  selector: 'app-categorias',
  standalone: true,
  imports: [ColComponent, ReactiveFormsModule, FormsModule],
  templateUrl: './categorias.html',
  styleUrl: './categorias.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class Categorias implements OnInit {
  formUtils = FormUtils;
  private fb = inject(FormBuilder);

  categoriasService = inject(CategoriasService);

  registros = signal<ICategoria[]>([]);
  editando = signal(false);
  mensajeError = signal('');

  myFormulario: FormGroup = this.fb.group({
    categoriaId: [0],
    nombre: ['', [Validators.required, Validators.maxLength(100)]],
    descripcion: ['', [Validators.maxLength(500)]],
    activo: [true]
  });

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.categoriasService.listarTodas().subscribe({
      next: (data) => this.registros.set(data),
      error: (err) => console.error('Error al cargar categorías:', err)
    });
  }

  onGuardar(): void {
    if (this.myFormulario.invalid) {
      this.myFormulario.markAllAsTouched();
      return;
    }

    this.mensajeError.set('');
    const valor = this.myFormulario.value;
    const peticion = this.editando()
      ? this.categoriasService.modificar(valor.categoriaId, valor)
      : this.categoriasService.insertar(valor);

    peticion.subscribe({
      next: () => {
        this.cancelarEdicion();
        this.cargar();
      },
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  editar(categoria: ICategoria): void {
    this.editando.set(true);
    this.myFormulario.patchValue(categoria);
  }

  eliminar(categoria: ICategoria): void {
    if (!confirm(`¿Eliminar la categoría ${categoria.nombre}?`)) return;

    this.categoriasService.eliminar(categoria.categoriaId).subscribe({
      next: () => this.cargar(),
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  cancelarEdicion(): void {
    this.editando.set(false);
    this.myFormulario.reset({ categoriaId: 0, activo: true });
  }
}
