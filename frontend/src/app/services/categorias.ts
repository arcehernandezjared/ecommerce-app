import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { ICategoria } from '../model/ICategoria';
import { IRespuestaApi } from '../model/IRespuestaApi';
import { environment } from '../../environments/environment';

const baseUrl = `${environment.baseUrl}/categorias`;

@Injectable({
  providedIn: 'root',
})
export class CategoriasService {
  private http = inject(HttpClient);

  listar(): Observable<ICategoria[]> {
    return this.http.get<IRespuestaApi<ICategoria[]>>(baseUrl).pipe(map((r) => r.datos));
  }

  listarTodas(): Observable<ICategoria[]> {
    return this.http.get<IRespuestaApi<ICategoria[]>>(`${baseUrl}/todas`).pipe(map((r) => r.datos));
  }

  obtener(id: number): Observable<ICategoria> {
    return this.http.get<IRespuestaApi<ICategoria>>(`${baseUrl}/${id}`).pipe(map((r) => r.datos));
  }

  insertar(categoria: Partial<ICategoria>): Observable<ICategoria> {
    return this.http.post<IRespuestaApi<ICategoria>>(baseUrl, categoria).pipe(map((r) => r.datos));
  }

  modificar(id: number, categoria: Partial<ICategoria>): Observable<ICategoria> {
    return this.http
      .put<IRespuestaApi<ICategoria>>(`${baseUrl}/${id}`, categoria)
      .pipe(map((r) => r.datos));
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<IRespuestaApi<object>>(`${baseUrl}/${id}`).pipe(map(() => undefined));
  }
}
