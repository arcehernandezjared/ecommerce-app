import { Component, inject, input } from '@angular/core';
import { Router } from '@angular/router';

import {
  ContainerComponent,
  HeaderComponent,
  HeaderNavComponent,
  HeaderTogglerDirective,
  SidebarToggleDirective
} from '@coreui/angular';

import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-default-header',
  imports: [
    ContainerComponent,
    HeaderTogglerDirective,
    SidebarToggleDirective,
    HeaderNavComponent
  ],
  templateUrl: './default-header.html',
  styleUrl: './default-header.css',
})
export class DefaultHeader extends HeaderComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  cerrarSesion(): void {
    this.auth.logout();
    this.router.navigateByUrl('/login');
  }

  irAlPanelAdmin(): void {
    this.router.navigateByUrl('/admin');
  }

  sidebarId = input('sidebar1');
}
