import { Component, CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import {
  AvatarComponent,
  ContainerComponent,
  ShadowOnScrollDirective,
  SidebarBrandComponent,
  SidebarComponent,
  SidebarFooterComponent,
  SidebarHeaderComponent,
  SidebarNavComponent,
  SidebarToggleDirective,
  SidebarTogglerDirective,
  type INavData
} from '@coreui/angular';
import { NgScrollbar } from 'ngx-scrollbar';
import { DefaultFooter } from '../default-footer/default-footer';
import { DefaultHeader } from '../default-header/default-header';

export const navItems: INavData[] = [
  {
    title: true,
    name: 'Catálogo'
  },
  {
    name: 'Categorías',
    url: '/admin/categorias',
    icon: 'icono-categorias'
  },
  {
    name: 'Productos',
    url: '/admin/productos',
    icon: 'icono-productos'
  },
  {
    title: true,
    name: 'Ventas'
  },
  {
    name: 'Clientes',
    url: '/admin/clientes',
    icon: 'icono-clientes'
  },
  {
    name: 'Pedidos',
    url: '/admin/pedidos',
    icon: 'icono-pedidos'
  }
];

@Component({
  selector: 'app-dashboard-principal',
  standalone: true,
  imports: [
  
    ContainerComponent,
    DefaultFooter,
    DefaultHeader,
    NgScrollbar,
    RouterLink,
    RouterOutlet,
    ShadowOnScrollDirective,
    SidebarBrandComponent,
    SidebarComponent,
    SidebarFooterComponent,
    SidebarHeaderComponent,
    SidebarNavComponent,
    SidebarToggleDirective,
    SidebarTogglerDirective
  ],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
  templateUrl: './dashboard-principal.html',
  styleUrl: './dashboard-principal.css',
})
export class DashboardPrincipal {
  public navItems = [...navItems];
}
