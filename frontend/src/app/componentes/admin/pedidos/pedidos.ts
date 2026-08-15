import { Component, CUSTOM_ELEMENTS_SCHEMA, inject, OnInit, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { ColComponent } from '@coreui/angular';
import { FormsModule } from '@angular/forms';
import { FormUtils } from '../../../utilitarios/utils';
import { PedidosService } from '../../../services/pedidos';
import { FacturasService } from '../../../services/facturas';
import { IPedido, EstadoPedido } from '../../../model/IPedido';
import { IFactura } from '../../../model/IFactura';

@Component({
  selector: 'app-pedidos-admin',
  standalone: true,
  imports: [ColComponent, FormsModule, CurrencyPipe, DatePipe],
  templateUrl: './pedidos.html',
  styleUrl: './pedidos.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class PedidosAdmin implements OnInit {
  pedidosService = inject(PedidosService);
  facturasService = inject(FacturasService);

  registros = signal<IPedido[]>([]);
  seleccionado = signal<IPedido | null>(null);
  factura = signal<IFactura | null>(null);
  mensajeError = signal('');

  estados: EstadoPedido[] = ['Pendiente', 'Pagado', 'Enviado', 'Entregado', 'Cancelado'];

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.pedidosService.listarTodos().subscribe({
      next: (data) => this.registros.set(data),
      error: (err) => console.error('Error al cargar pedidos:', err)
    });
  }

  verDetalle(pedido: IPedido): void {
    this.seleccionado.set(pedido);
    this.factura.set(null);
    this.facturasService.obtenerPorPedido(pedido.pedidoId).subscribe({
      next: (data) => this.factura.set(data),
      error: () => this.factura.set(null)
    });
  }

  cerrarDetalle(): void {
    this.seleccionado.set(null);
    this.factura.set(null);
  }

  cambiarEstado(pedido: IPedido, estado: string): void {
    this.mensajeError.set('');
    this.pedidosService.cambiarEstado(pedido.pedidoId, estado).subscribe({
      next: (actualizado) => {
        this.seleccionado.set(actualizado);
        this.cargar();
      },
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }
}
