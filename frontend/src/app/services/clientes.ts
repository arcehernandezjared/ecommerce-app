import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { ICliente } from '../model/ICliente';
import { IRespuestaApi } from '../model/IRespuestaApi';
import { environment } from '../../environments/environment';

const baseUrl = `${environment.baseUrl}/clientes`;

@Injectable({
  providedIn: 'root',
})
export class ClientesService {
  private http = inject(HttpClient);

  listar(): Observable<ICliente[]> {
    return this.http.get<IRespuestaApi<ICliente[]>>(baseUrl).pipe(map((r) => r.datos));
  }

  obtener(id: number): Observable<ICliente> {
    return this.http.get<IRespuestaApi<ICliente>>(`${baseUrl}/${id}`).pipe(map((r) => r.datos));
  }

  buscar(texto: string): Observable<ICliente[]> {
    return this.http
      .get<IRespuestaApi<ICliente[]>>(`${baseUrl}/buscar`, { params: { texto } })
      .pipe(map((r) => r.datos));
  }

  modificar(id: number, cliente: Partial<ICliente>): Observable<ICliente> {
    return this.http
      .put<IRespuestaApi<ICliente>>(`${baseUrl}/${id}`, cliente)
      .pipe(map((r) => r.datos));
  }
}
