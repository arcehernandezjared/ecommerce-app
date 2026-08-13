import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { IPedido } from '../model/IPedido';
import { IRespuestaApi } from '../model/IRespuestaApi';
import { environment } from '../../environments/environment';

const baseUrl = `${environment.baseUrl}/pedidos`;

@Injectable({
  providedIn: 'root',
})
export class PedidosService {
  private http = inject(HttpClient);

  misPedidos(): Observable<IPedido[]> {
    return this.http.get<IRespuestaApi<IPedido[]>>(`${baseUrl}/mis-pedidos`).pipe(map((r) => r.datos));
  }

  obtenerPropio(id: number): Observable<IPedido> {
    return this.http
      .get<IRespuestaApi<IPedido>>(`${baseUrl}/mis-pedidos/${id}`)
      .pipe(map((r) => r.datos));
  }

  crear(direccionId: number): Observable<IPedido> {
    return this.http
      .post<IRespuestaApi<IPedido>>(baseUrl, { direccionId })
      .pipe(map((r) => r.datos));
  }

  listarTodos(): Observable<IPedido[]> {
    return this.http.get<IRespuestaApi<IPedido[]>>(baseUrl).pipe(map((r) => r.datos));
  }

  obtenerAdmin(id: number): Observable<IPedido> {
    return this.http.get<IRespuestaApi<IPedido>>(`${baseUrl}/${id}`).pipe(map((r) => r.datos));
  }

  cambiarEstado(id: number, estado: string): Observable<IPedido> {
    return this.http
      .put<IRespuestaApi<IPedido>>(`${baseUrl}/${id}/estado`, { estado })
      .pipe(map((r) => r.datos));
  }
}
