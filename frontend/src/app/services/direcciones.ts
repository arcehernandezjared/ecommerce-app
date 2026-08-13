import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { IDireccion } from '../model/IDireccion';
import { IRespuestaApi } from '../model/IRespuestaApi';
import { environment } from '../../environments/environment';

const baseUrl = `${environment.baseUrl}/direcciones`;

@Injectable({
  providedIn: 'root',
})
export class DireccionesService {
  private http = inject(HttpClient);

  listar(): Observable<IDireccion[]> {
    return this.http.get<IRespuestaApi<IDireccion[]>>(baseUrl).pipe(map((r) => r.datos));
  }

  obtener(id: number): Observable<IDireccion> {
    return this.http.get<IRespuestaApi<IDireccion>>(`${baseUrl}/${id}`).pipe(map((r) => r.datos));
  }

  insertar(direccion: Partial<IDireccion>): Observable<IDireccion> {
    return this.http.post<IRespuestaApi<IDireccion>>(baseUrl, direccion).pipe(map((r) => r.datos));
  }

  modificar(id: number, direccion: Partial<IDireccion>): Observable<IDireccion> {
    return this.http
      .put<IRespuestaApi<IDireccion>>(`${baseUrl}/${id}`, direccion)
      .pipe(map((r) => r.datos));
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<IRespuestaApi<object>>(`${baseUrl}/${id}`).pipe(map(() => undefined));
  }
}
