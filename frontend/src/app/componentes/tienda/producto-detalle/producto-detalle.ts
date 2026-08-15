import { Component, inject, OnInit, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ProductosService } from '../../../services/productos';
import { CarritoService } from '../../../services/carrito';
import { AuthService } from '../../../services/auth';
import { IProducto } from '../../../model/IProducto';
import { FormUtils } from '../../../utilitarios/utils';

@Component({
  selector: 'app-producto-detalle',
  standalone: true,
  imports: [CurrencyPipe, FormsModule, RouterLink],
  templateUrl: './producto-detalle.html',
  styleUrl: './producto-detalle.scss'
})
export class ProductoDetalle implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productosService = inject(ProductosService);
  private carritoService = inject(CarritoService);
  auth = inject(AuthService);

  producto = signal<IProducto | null>(null);
  cantidad = 1;
  mensaje = signal('');
  mensajeError = signal('');

  private readonly colorMap: Record<string, string> = {
    rojo: '#4d121b',
    azul: '#0f2664',
    negro: '#111214',
    blanco: '#f5f5f5',
    gris: '#42464f',
    verde: '#1f4f34',
    naranja: '#9f471b',
    amarillo: '#7b5c10',
    morado: '#3d1a5b',
    rosa: '#6b1f3f',
    celeste: '#14506b',
    cafe: '#3e2a1a',
    turquesa: '#0f5c56',
  };

  fondoProducto(producto: IProducto | null): string {
    if (!producto) {
      return '#131418';
    }

    const color = producto.color?.trim();
    if (color) {
      return this.mapColor(color);
    }

    const texto = `${producto.nombre} ${producto.categoriaNombre} ${producto.descripcion ?? ''}`.toLowerCase();
    return this.mapColor(texto);
  }

  private mapColor(value: string): string {
    const normalized = value.toLowerCase();
    for (const key of Object.keys(this.colorMap)) {
      if (normalized.includes(key)) {
        return this.colorMap[key];
      }
    }

    if (normalized.includes('#')) {
      return normalized.match(/#([0-9a-f]{3,6})/)?.[0] ?? '#131418';
    }

    return '#181a20';
  }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.productosService.obtener(id).subscribe({
      next: (data) => this.producto.set(data),
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  agregarAlCarrito(): void {
    const producto = this.producto();
    if (!producto) return;

    if (!this.auth.esCliente()) {
      this.router.navigateByUrl('/login');
      return;
    }

    this.mensaje.set('');
    this.mensajeError.set('');
    this.carritoService.agregarItem(producto.productoId, this.cantidad).subscribe({
      next: () => this.mensaje.set('Producto agregado al carrito.'),
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }
}
