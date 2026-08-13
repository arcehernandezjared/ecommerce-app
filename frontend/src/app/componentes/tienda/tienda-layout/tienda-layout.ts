import { Component, inject, OnInit } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../../../services/auth';
import { CarritoService } from '../../../services/carrito';

@Component({
  selector: 'app-tienda-layout',
  standalone: true,
  imports: [RouterLink, RouterOutlet],
  templateUrl: './tienda-layout.html',
  styleUrl: './tienda-layout.scss'
})
export class TiendaLayout implements OnInit {
  auth = inject(AuthService);
  carritoService = inject(CarritoService);
  private router = inject(Router);

  ngOnInit(): void {
    if (this.auth.esCliente()) {
      this.carritoService.cargarContador();
    }
  }

  cerrarSesion(): void {
    this.auth.logout();
    this.carritoService.resetContador();
    this.router.navigateByUrl('/tienda');
  }
}
