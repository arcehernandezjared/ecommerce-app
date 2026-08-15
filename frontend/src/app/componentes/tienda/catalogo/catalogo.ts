import { Component, inject, OnInit, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ProductosService } from '../../../services/productos';
import { CategoriasService } from '../../../services/categorias';
import { CarritoService } from '../../../services/carrito';
import { AuthService } from '../../../services/auth';
import { IProducto } from '../../../model/IProducto';
import { ICategoria } from '../../../model/ICategoria';
import { FormUtils } from '../../../utilitarios/utils';

@Component({
  selector: 'app-catalogo',
  standalone: true,
  imports: [CurrencyPipe, FormsModule, RouterLink],
  templateUrl: './catalogo.html',
  styleUrl: './catalogo.scss'
})
export class Catalogo implements OnInit {
  private productosService = inject(ProductosService);
  private categoriasService = inject(CategoriasService);
  private carritoService = inject(CarritoService);
  private router = inject(Router);
  auth = inject(AuthService);

  productos = signal<IProducto[]>([]);
  categorias = signal<ICategoria[]>([]);
  filtro = '';
  categoriaSeleccionada: number | null = null;
  mensaje = signal('');

  ngOnInit(): void {
    this.categoriasService.listar().subscribe({ next: (data) => this.categorias.set(data) });
    this.buscar();
  }

  buscar(): void {
    this.productosService
      .buscar(this.filtro.trim() || undefined, this.categoriaSeleccionada ?? undefined)
      .subscribe({
        next: (data) => this.productos.set(data),
        error: (err) => console.error('Error al cargar productos:', err)
      });
  }

  agregarAlCarrito(producto: IProducto): void {
    if (!this.auth.esCliente()) {
      this.router.navigateByUrl('/login');
      return;
    }

    this.mensaje.set('');
    this.carritoService.agregarItem(producto.productoId, 1).subscribe({
      next: () => this.mensaje.set(`${producto.nombre} agregado al carrito.`),
      error: (err) => this.mensaje.set(FormUtils.extraerMensajeError(err))
    });
  }
}
