export interface IDireccion {
  direccionId: number;
  clienteId: number;
  etiqueta: string;
  linea1: string;
  linea2?: string;
  ciudad: string;
  provincia: string;
  codigoPostal: string;
  pais: string;
  esPredeterminada: boolean;
  activo: boolean;
}
