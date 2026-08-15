import { Component, inject, OnInit, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { PedidosService } from '../../../services/pedidos';
import { PagosService } from '../../../services/pagos';
import { IPedido } from '../../../model/IPedido';
import { FormUtils } from '../../../utilitarios/utils';

@Component({
  selector: 'app-pago',
  standalone: true,
  imports: [CurrencyPipe, ReactiveFormsModule],
  templateUrl: './pago.html',
  styleUrl: './pago.scss'
})
export class Pago implements OnInit {
  formUtils = FormUtils;
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private pedidosService = inject(PedidosService);
  private pagosService = inject(PagosService);

  pedido = signal<IPedido | null>(null);
  mensajeError = signal('');
  procesando = signal(false);
  pagado = signal(false);

  pagoForm: FormGroup = this.fb.group({
    metodoPago: ['Tarjeta de Crédito', [Validators.required]],
    numeroTarjeta: ['', [Validators.pattern(/^\d{4}\s?\d{4}\s?\d{4}\s?\d{4}$/)]]
  });

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('pedidoId'));
    this.pedidosService.obtenerPropio(id).subscribe({
      next: (data) => this.pedido.set(data),
      error: (err) => this.mensajeError.set(FormUtils.extraerMensajeError(err))
    });
  }

  pagar(): void {
    const pedido = this.pedido();
    if (!pedido) return;

    if (this.pagoForm.invalid) {
      this.pagoForm.markAllAsTouched();
      return;
    }

    this.mensajeError.set('');
    this.procesando.set(true);
    const { metodoPago, numeroTarjeta } = this.pagoForm.value;

    this.pagosService.procesarPago(pedido.pedidoId, metodoPago, numeroTarjeta).subscribe({
      next: () => {
        this.procesando.set(false);
        this.pagado.set(true);
      },
      error: (err) => {
        this.procesando.set(false);
        this.mensajeError.set(FormUtils.extraerMensajeError(err));
      }
    });
  }

  irAMisPedidos(): void {
    this.router.navigateByUrl('/tienda/mis-pedidos');
  }
}
