export type EstadoPedido = 'Pendiente' | 'Pagado' | 'Enviado' | 'Entregado' | 'Cancelado';

export interface IDetallePedido {
  detallePedidoId: number;
  productoId: number;
  productoNombre: string;
  cantidad: number;
  precioUnitario: number;
  subtotal: number;
}

export interface IPedido {
  pedidoId: number;
  clienteId: number;
  clienteNombre: string;
  direccionId: number;
  direccionTexto: string;
  fechaPedido: string;
  estado: EstadoPedido;
  subtotal: number;
  impuesto: number;
  total: number;
  detalles: IDetallePedido[];
}
