export interface IProducto {
  productoId: number;
  categoriaId: number;
  categoriaNombre: string;
  nombre: string;
  descripcion?: string;
  sku: string;
  precio: number;
  stock: number;
  imagenUrl?: string;
  color?: string;
  activo: boolean;
}
