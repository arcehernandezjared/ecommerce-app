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
    iconComponent: { name: 'cil-tags' }
  },
  {
    name: 'Productos',
    url: '/admin/productos',
    iconComponent: { name: 'cil-basket' }
  },
  {
    title: true,
    name: 'Ventas'
  },
  {
    name: 'Clientes',
    url: '/admin/clientes',
    iconComponent: { name: 'cil-user' }
  },
  {
    name: 'Pedidos',
    url: '/admin/pedidos',
    iconComponent: { name: 'cil-notes' }
  }
];

@Component({
  selector: 'app-dashboard-principal',
  standalone: true,
  imports: [
    AvatarComponent,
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
