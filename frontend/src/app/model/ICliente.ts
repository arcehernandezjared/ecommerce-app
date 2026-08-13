export interface ICliente {
  clienteId: number;
  nombre: string;
  apellidos: string;
  correo: string;
  telefono?: string;
  activo: boolean;
}
