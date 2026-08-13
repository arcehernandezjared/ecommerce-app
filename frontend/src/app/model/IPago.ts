export interface IPago {
  pagoId: number;
  pedidoId: number;
  metodoPago: string;
  montoPagado: number;
  estado: 'Aprobado' | 'Rechazado';
  referenciaTransaccion: string;
  fechaPago: string;
}
