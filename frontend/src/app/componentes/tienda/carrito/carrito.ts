import { Component, inject, OnInit, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CarritoService } from '../../../services/carrito';
import { ICarrito } from '../../../model/ICarrito';
import { FormUtils } from '../../../utilitarios/utils';

@Component({
  selector: 'app-carrito',
  standalone: true,
  imports: [CurrencyPipe, FormsModule, RouterLink],
  templateUrl: './carrito.html',
  styleUrl: './carrito.scss'
})
export class Carrito implements OnInit {
  private carritoService = inject(CarritoService);
  private router = inject(Router);

  carrito = signal<ICarrito | null>(null);
  mensajeError = signal('');

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.carritoService.obtener().subscribe({
      next: (data) => this.carrito.set(data),
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  actualizarCantidad(carritoItemId: number, cantidad: number): void {
    if (cantidad < 1) return;

    this.carritoService.actualizarItem(carritoItemId, cantidad).subscribe({
      next: (data) => this.carrito.set(data),
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  eliminar(carritoItemId: number): void {
    this.carritoService.eliminarItem(carritoItemId).subscribe({
      next: (data) => this.carrito.set(data),
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  vaciar(): void {
    if (!confirm('¿Vaciar el carrito?')) return;

    this.carritoService.vaciar().subscribe({
      next: (data) => this.carrito.set(data),
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  irACheckout(): void {
    this.router.navigateByUrl('/tienda/checkout');
  }
}
