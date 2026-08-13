import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { IPago } from '../model/IPago';
import { IRespuestaApi } from '../model/IRespuestaApi';
import { environment } from '../../environments/environment';

const baseUrl = `${environment.baseUrl}/pagos`;

@Injectable({
  providedIn: 'root',
})
export class PagosService {
  private http = inject(HttpClient);

  procesarPago(pedidoId: number, metodoPago: string, numeroTarjeta?: string): Observable<IPago> {
    return this.http
      .post<IRespuestaApi<IPago>>(baseUrl, { pedidoId, metodoPago, numeroTarjeta })
      .pipe(map((r) => r.datos));
  }

  listarPorPedido(pedidoId: number): Observable<IPago[]> {
    return this.http
      .get<IRespuestaApi<IPago[]>>(`${baseUrl}/pedido/${pedidoId}`)
      .pipe(map((r) => r.datos));
  }
}
