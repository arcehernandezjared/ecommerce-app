export interface IRespuestaApi<T> {
  exitoso: boolean;
  mensaje: string;
  datos: T;
  errores: string[];
}
