export interface ICarritoItem {
  carritoItemId: number;
  productoId: number;
  productoNombre: string;
  productoImagenUrl?: string;
  precioUnitario: number;
  cantidad: number;
  stockDisponible: number;
  subtotal: number;
}

export interface ICarrito {
  carritoId: number;
  clienteId: number;
  items: ICarritoItem[];
  total: number;
}
