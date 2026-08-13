import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError, map, tap } from 'rxjs/operators';
import { ICarrito } from '../model/ICarrito';
import { IRespuestaApi } from '../model/IRespuestaApi';
import { environment } from '../../environments/environment';

const baseUrl = `${environment.baseUrl}/carrito`;

@Injectable({
  providedIn: 'root',
})
export class CarritoService {
  private http = inject(HttpClient);

  totalItems = signal(0);

  obtener(): Observable<ICarrito> {
    return this.http
      .get<IRespuestaApi<ICarrito>>(baseUrl)
      .pipe(map((r) => r.datos), tap((carrito) => this.actualizarContador(carrito)));
  }

  agregarItem(productoId: number, cantidad: number): Observable<ICarrito> {
    return this.http
      .post<IRespuestaApi<ICarrito>>(`${baseUrl}/items`, { productoId, cantidad })
      .pipe(map((r) => r.datos), tap((carrito) => this.actualizarContador(carrito)));
  }

  actualizarItem(carritoItemId: number, cantidad: number): Observable<ICarrito> {
    return this.http
      .put<IRespuestaApi<ICarrito>>(`${baseUrl}/items/${carritoItemId}`, { cantidad })
      .pipe(map((r) => r.datos), tap((carrito) => this.actualizarContador(carrito)));
  }

  eliminarItem(carritoItemId: number): Observable<ICarrito> {
    return this.http
      .delete<IRespuestaApi<ICarrito>>(`${baseUrl}/items/${carritoItemId}`)
      .pipe(map((r) => r.datos), tap((carrito) => this.actualizarContador(carrito)));
  }

  vaciar(): Observable<ICarrito> {
    return this.http
      .delete<IRespuestaApi<ICarrito>>(baseUrl)
      .pipe(map((r) => r.datos), tap((carrito) => this.actualizarContador(carrito)));
  }

  cargarContador(): void {
    this.obtener()
      .pipe(catchError(() => of(null)))
      .subscribe();
  }

  resetContador(): void {
    this.totalItems.set(0);
  }

  private actualizarContador(carrito: ICarrito): void {
    this.totalItems.set(carrito.items.reduce((suma, item) => suma + item.cantidad, 0));
  }
}
