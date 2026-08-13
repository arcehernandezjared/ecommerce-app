import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { IFactura } from '../model/IFactura';
import { IRespuestaApi } from '../model/IRespuestaApi';
import { environment } from '../../environments/environment';

const baseUrl = `${environment.baseUrl}/facturas`;

@Injectable({
  providedIn: 'root',
})
export class FacturasService {
  private http = inject(HttpClient);

  obtenerPorPedido(pedidoId: number): Observable<IFactura> {
    return this.http
      .get<IRespuestaApi<IFactura>>(`${baseUrl}/pedido/${pedidoId}`)
      .pipe(map((r) => r.datos));
  }
}
