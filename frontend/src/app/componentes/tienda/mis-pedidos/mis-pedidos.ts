import { Component, inject, OnInit, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { PedidosService } from '../../../services/pedidos';
import { FacturasService } from '../../../services/facturas';
import { IPedido } from '../../../model/IPedido';
import { IFactura } from '../../../model/IFactura';

@Component({
  selector: 'app-mis-pedidos',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './mis-pedidos.html',
  styleUrl: './mis-pedidos.scss'
})
export class MisPedidos implements OnInit {
  private pedidosService = inject(PedidosService);
  private facturasService = inject(FacturasService);

  pedidos = signal<IPedido[]>([]);
  seleccionado = signal<IPedido | null>(null);
  factura = signal<IFactura | null>(null);

  ngOnInit(): void {
    this.pedidosService.misPedidos().subscribe({ next: (data) => this.pedidos.set(data) });
  }

  verDetalle(pedido: IPedido): void {
    this.seleccionado.set(pedido);
    this.factura.set(null);

    if (pedido.estado !== 'Pendiente') {
      this.facturasService.obtenerPorPedido(pedido.pedidoId).subscribe({
        next: (data) => this.factura.set(data),
        error: () => this.factura.set(null)
      });
    }
  }

  cerrarDetalle(): void {
    this.seleccionado.set(null);
    this.factura.set(null);
  }
}
