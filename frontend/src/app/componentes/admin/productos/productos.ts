import { Component, CUSTOM_ELEMENTS_SCHEMA, inject, OnInit, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ColComponent } from '@coreui/angular';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { FormUtils } from '../../../utilitarios/utils';
import { ProductosService } from '../../../services/productos';
import { CategoriasService } from '../../../services/categorias';
import { IProducto } from '../../../model/IProducto';
import { ICategoria } from '../../../model/ICategoria';

@Component({
  selector: 'app-productos',
  standalone: true,
  imports: [ColComponent, ReactiveFormsModule, FormsModule, CurrencyPipe],
  templateUrl: './productos.html',
  styleUrl: './productos.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class Productos implements OnInit {
  formUtils = FormUtils;
  private fb = inject(FormBuilder);

  productosService = inject(ProductosService);
  categoriasService = inject(CategoriasService);

  registros = signal<IProducto[]>([]);
  categorias = signal<ICategoria[]>([]);
  filtro = '';
  editando = signal(false);
  mensajeError = signal('');
  subiendoImagen = signal(false);

  myFormulario: FormGroup = this.fb.group({
    productoId: [0],
    categoriaId: [0, [Validators.required, Validators.min(1)]],
    nombre: ['', [Validators.required, Validators.maxLength(150)]],
    descripcion: ['', [Validators.maxLength(1000)]],
    sku: ['', [Validators.required, Validators.maxLength(50)]],
    precio: [0, [Validators.required, Validators.min(0)]],
    stock: [0, [Validators.required, Validators.min(0)]],
    imagenUrl: ['', [Validators.maxLength(500)]],
    color: [''],
    activo: [true]
  });

  paletaColores = [
    { valor: 'rojo', etiqueta: 'Rojo', hex: '#4d121b' },
    { valor: 'azul', etiqueta: 'Azul', hex: '#0f2664' },
    { valor: 'negro', etiqueta: 'Negro', hex: '#111214' },
    { valor: 'blanco', etiqueta: 'Blanco', hex: '#f5f5f5' },
    { valor: 'gris', etiqueta: 'Gris', hex: '#42464f' },
    { valor: 'verde', etiqueta: 'Verde', hex: '#1f4f34' },
    { valor: 'naranja', etiqueta: 'Naranja', hex: '#9f471b' },
    { valor: 'amarillo', etiqueta: 'Amarillo', hex: '#7b5c10' },
    { valor: 'morado', etiqueta: 'Morado', hex: '#3d1a5b' },
    { valor: 'rosa', etiqueta: 'Rosa', hex: '#6b1f3f' },
    { valor: 'celeste', etiqueta: 'Celeste', hex: '#14506b' },
    { valor: 'cafe', etiqueta: 'Café', hex: '#3e2a1a' },
    { valor: 'turquesa', etiqueta: 'Turquesa', hex: '#0f5c56' },
  ];

  seleccionarColor(valor: string): void {
    const actual = this.myFormulario.value.color;
    this.myFormulario.patchValue({ color: actual === valor ? '' : valor });
  }

  ngOnInit(): void {
    this.categoriasService.listarTodas().subscribe({ next: (data) => this.categorias.set(data) });
    this.cargar();
  }

  cargar(): void {
    this.productosService.listarTodos().subscribe({
      next: (data) => this.registros.set(data),
      error: (err) => console.error('Error al cargar productos:', err)
    });
  }

  buscar(): void {
    if (!this.filtro.trim()) {
      this.cargar();
      return;
    }
    this.productosService.buscar(this.filtro.trim()).subscribe({
      next: (data) => this.registros.set(data),
      error: (err) => console.error('Error al buscar productos:', err)
    });
  }

  onArchivoSeleccionado(event: Event): void {
    const input = event.target as HTMLInputElement;
    const archivo = input.files?.[0];
    if (!archivo) return;

    this.mensajeError.set('');
    this.subiendoImagen.set(true);
    this.productosService.subirImagen(archivo).subscribe({
      next: (url) => {
        this.myFormulario.patchValue({ imagenUrl: url });
        this.subiendoImagen.set(false);
      },
      error: (err) => {
        this.mensajeError.set(FormUtils.extraerMensajeError(err));
        this.subiendoImagen.set(false);
      }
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
      ? this.productosService.modificar(valor.productoId, valor)
      : this.productosService.insertar(valor);

    peticion.subscribe({
      next: () => {
        this.cancelarEdicion();
        this.cargar();
      },
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  editar(producto: IProducto): void {
    this.editando.set(true);
    this.myFormulario.patchValue(producto);
  }

  eliminar(producto: IProducto): void {
    if (!confirm(`¿Eliminar el producto ${producto.nombre}?`)) return;

    this.productosService.eliminar(producto.productoId).subscribe({
      next: () => this.cargar(),
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  cancelarEdicion(): void {
    this.editando.set(false);
    this.myFormulario.reset({ productoId: 0, categoriaId: 0, precio: 0, stock: 0, activo: true });
  }
}
