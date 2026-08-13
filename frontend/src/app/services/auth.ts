import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { map } from 'rxjs/operators';
import { IAuthRespuesta, ILogin, IRegistro } from '../model/IAuth';
import { IRespuestaApi } from '../model/IRespuestaApi';
import { environment } from '../../environments/environment';

const baseUrl = `${environment.baseUrl}/auth`;
const CLAVE_STORAGE = 'ecommerce_sesion';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);

  usuarioActual = signal<IAuthRespuesta | null>(this.leerSesionGuardada());

  registro(dto: IRegistro): Observable<IAuthRespuesta> {
    return this.http
      .post<IRespuestaApi<IAuthRespuesta>>(`${baseUrl}/registro`, dto)
      .pipe(
        map((r) => r.datos),
        tap((sesion) => this.guardarSesion(sesion))
      );
  }

  login(dto: ILogin): Observable<IAuthRespuesta> {
    return this.http
      .post<IRespuestaApi<IAuthRespuesta>>(`${baseUrl}/login`, dto)
      .pipe(
        map((r) => r.datos),
        tap((sesion) => this.guardarSesion(sesion))
      );
  }

  logout(): void {
    localStorage.removeItem(CLAVE_STORAGE);
    this.usuarioActual.set(null);
  }

  obtenerToken(): string | null {
    return this.usuarioActual()?.token ?? null;
  }

  estaAutenticado(): boolean {
    return this.usuarioActual() !== null;
  }

  esAdmin(): boolean {
    return this.usuarioActual()?.rol === 'Admin';
  }

  esCliente(): boolean {
    return this.usuarioActual()?.rol === 'Cliente';
  }

  private guardarSesion(sesion: IAuthRespuesta): void {
    localStorage.setItem(CLAVE_STORAGE, JSON.stringify(sesion));
    this.usuarioActual.set(sesion);
  }

  private leerSesionGuardada(): IAuthRespuesta | null {
    const valor = localStorage.getItem(CLAVE_STORAGE);
    if (!valor) return null;

    try {
      return JSON.parse(valor) as IAuthRespuesta;
    } catch {
      return null;
    }
  }
}
