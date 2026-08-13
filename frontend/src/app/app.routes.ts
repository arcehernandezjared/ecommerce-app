import { Routes } from '@angular/router';
import { DashboardPrincipal } from './componentes/dashboard-principal/dashboard-principal';
import { TiendaLayout } from './componentes/tienda/tienda-layout/tienda-layout';
import { Catalogo } from './componentes/tienda/catalogo/catalogo';
import { ProductoDetalle } from './componentes/tienda/producto-detalle/producto-detalle';
import { Carrito } from './componentes/tienda/carrito/carrito';
import { Checkout } from './componentes/tienda/checkout/checkout';
import { Pago } from './componentes/tienda/pago/pago';
import { MisPedidos } from './componentes/tienda/mis-pedidos/mis-pedidos';
import { Login } from './componentes/auth/login/login';
import { Registro } from './componentes/auth/registro/registro';
import { Categorias } from './componentes/admin/categorias/categorias';
import { Productos } from './componentes/admin/productos/productos';
import { ClientesAdmin } from './componentes/admin/clientes/clientes';
import { PedidosAdmin } from './componentes/admin/pedidos/pedidos';
import { adminGuard, clienteGuard } from './auth/guards';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'registro', component: Registro },
  {
    path: 'tienda',
    component: TiendaLayout,
    children: [
      { path: '', component: Catalogo },
      { path: 'producto/:id', component: ProductoDetalle },
      { path: 'carrito', component: Carrito, canActivate: [clienteGuard] },
      { path: 'checkout', component: Checkout, canActivate: [clienteGuard] },
      { path: 'pago/:pedidoId', component: Pago, canActivate: [clienteGuard] },
      { path: 'mis-pedidos', component: MisPedidos, canActivate: [clienteGuard] }
    ]
  },
  {
    path: 'admin',
    component: DashboardPrincipal,
    canActivate: [adminGuard],
    children: [
      { path: '', redirectTo: 'productos', pathMatch: 'full' },
      { path: 'categorias', component: Categorias },
      { path: 'productos', component: Productos },
      { path: 'clientes', component: ClientesAdmin },
      { path: 'pedidos', component: PedidosAdmin }
    ]
  },
  { path: '', redirectTo: 'tienda', pathMatch: 'full' },
  { path: '**', redirectTo: 'tienda' }
];
