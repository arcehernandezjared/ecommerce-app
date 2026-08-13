import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { IProducto } from '../model/IProducto';
import { IRespuestaApi } from '../model/IRespuestaApi';
import { environment } from '../../environments/environment';

const baseUrl = `${environment.baseUrl}/productos`;

@Injectable({
  providedIn: 'root',
})
export class ProductosService {
  private http = inject(HttpClient);

  buscar(texto?: string, categoriaId?: number): Observable<IProducto[]> {
    const params: Record<string, string> = {};
    if (texto) params['texto'] = texto;
    if (categoriaId) params['categoriaId'] = categoriaId.toString();

    return this.http
      .get<IRespuestaApi<IProducto[]>>(baseUrl, { params })
      .pipe(map((r) => r.datos));
  }

  listarTodos(): Observable<IProducto[]> {
    return this.http.get<IRespuestaApi<IProducto[]>>(`${baseUrl}/todos`).pipe(map((r) => r.datos));
  }

  obtener(id: number): Observable<IProducto> {
    return this.http.get<IRespuestaApi<IProducto>>(`${baseUrl}/${id}`).pipe(map((r) => r.datos));
  }

  insertar(producto: Partial<IProducto>): Observable<IProducto> {
    return this.http.post<IRespuestaApi<IProducto>>(baseUrl, producto).pipe(map((r) => r.datos));
  }

  modificar(id: number, producto: Partial<IProducto>): Observable<IProducto> {
    return this.http
      .put<IRespuestaApi<IProducto>>(`${baseUrl}/${id}`, producto)
      .pipe(map((r) => r.datos));
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<IRespuestaApi<object>>(`${baseUrl}/${id}`).pipe(map(() => undefined));
  }

  subirImagen(archivo: File): Observable<string> {
    const formData = new FormData();
    formData.append('archivo', archivo);

    return this.http
      .post<IRespuestaApi<string>>(`${baseUrl}/imagen`, formData)
      .pipe(map((r) => r.datos));
  }
}
