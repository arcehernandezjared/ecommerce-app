import { Component, inject, OnInit, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { DireccionesService } from '../../../services/direcciones';
import { CarritoService } from '../../../services/carrito';
import { PedidosService } from '../../../services/pedidos';
import { IDireccion } from '../../../model/IDireccion';
import { ICarrito } from '../../../model/ICarrito';
import { FormUtils } from '../../../utilitarios/utils';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CurrencyPipe, FormsModule, ReactiveFormsModule],
  templateUrl: './checkout.html',
  styleUrl: './checkout.scss'
})
export class Checkout implements OnInit {
  formUtils = FormUtils;
  private fb = inject(FormBuilder);
  private direccionesService = inject(DireccionesService);
  private carritoService = inject(CarritoService);
  private pedidosService = inject(PedidosService);
  private router = inject(Router);

  carrito = signal<ICarrito | null>(null);
  direcciones = signal<IDireccion[]>([]);
  direccionSeleccionada: number | null = null;
  mostrarFormNuevaDireccion = signal(false);
  mensajeError = signal('');
  procesando = signal(false);

  nuevaDireccionForm: FormGroup = this.fb.group({
    etiqueta: ['Casa', [Validators.required, Validators.maxLength(50)]],
    linea1: ['', [Validators.required, Validators.maxLength(200)]],
    linea2: ['', [Validators.maxLength(200)]],
    ciudad: ['', [Validators.required, Validators.maxLength(100)]],
    provincia: ['', [Validators.required, Validators.maxLength(100)]],
    codigoPostal: ['', [Validators.required, Validators.maxLength(20)]],
    pais: ['', [Validators.required, Validators.maxLength(100)]],
    esPredeterminada: [true]
  });

  ngOnInit(): void {
    this.carritoService.obtener().subscribe({ next: (data) => this.carrito.set(data) });
    this.cargarDirecciones();
  }

  cargarDirecciones(): void {
    this.direccionesService.listar().subscribe({
      next: (data) => {
        this.direcciones.set(data);
        const predeterminada = data.find((d) => d.esPredeterminada) ?? data[0];
        this.direccionSeleccionada = predeterminada?.direccionId ?? null;
        this.mostrarFormNuevaDireccion.set(data.length === 0);
      }
    });
  }

  guardarNuevaDireccion(): void {
    if (this.nuevaDireccionForm.invalid) {
      this.nuevaDireccionForm.markAllAsTouched();
      return;
    }

    this.direccionesService.insertar(this.nuevaDireccionForm.value).subscribe({
      next: (creada) => {
        this.mostrarFormNuevaDireccion.set(false);
        this.nuevaDireccionForm.reset({ etiqueta: 'Casa', esPredeterminada: true });
        this.cargarDirecciones();
        this.direccionSeleccionada = creada.direccionId;
      },
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  confirmarPedido(): void {
    if (!this.direccionSeleccionada) {
      this.mensajeError.set('Selecciona una dirección de envío.');
      return;
    }

    this.mensajeError.set('');
    this.procesando.set(true);
    this.pedidosService.crear(this.direccionSeleccionada).subscribe({
      next: (pedido) => {
        this.carritoService.resetContador();
        this.router.navigateByUrl(`/tienda/pago/${pedido.pedidoId}`);
      },
      error: (err) => {
        this.procesando.set(false);
        this.mensajeError.set(FormUtils.extraerMensajeError(err));
      }
    });
  }
}
