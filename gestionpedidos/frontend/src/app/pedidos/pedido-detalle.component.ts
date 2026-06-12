import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute, RouterLink } from '@angular/router';

interface PedidoDetalle {
  id: number;
  clienteId: number;
  estado: number;
  total: number;
  creadoEn: string;
  lineas: Array<{
    nombreProducto: string;
    cantidad: number;
    precioUnitario: number;
  }>;
}

@Component({
  selector: 'app-pedido-detalle',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <section style="padding: var(--espacio-6);">
      <a routerLink="/pedidos">← Volver</a>

      @let p = pedido();
      @if (cargando()) {
        <p>Cargando…</p>
      } @else if (error()) {
        <p style="color: var(--color-peligro);">{{ error() }}</p>
      } @else if (p) {
        <h1>Pedido #{{ p.id }}</h1>
        <p>Cliente: {{ p.clienteId }}</p>
        <p>Estado: {{ p.estado }}</p>
        <p>Total: {{ p.total | number:'1.2-2' }}</p>

        <h2>Lineas</h2>
        <ul>
          @for (linea of p.lineas; track $index) {
            <li>
              {{ linea.nombreProducto }} — {{ linea.cantidad }} × {{ linea.precioUnitario | number:'1.2-2' }}
            </li>
          }
        </ul>
      }
    </section>
  `,
})
export class PedidoDetalleComponent implements OnInit {
  private readonly ruta = inject(ActivatedRoute);
  private readonly http = inject(HttpClient);

  readonly pedido = signal<PedidoDetalle | null>(null);
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    const id = this.ruta.snapshot.paramMap.get('id');
    if (!id) {
      this.error.set('Falta el id del pedido.');
      this.cargando.set(false);
      return;
    }

    this.http.get<PedidoDetalle>(`/api/pedidos/${id}`).subscribe({
      next: datos => {
        this.pedido.set(datos);
        this.cargando.set(false);
      },
      error: err => {
        this.error.set(err?.message ?? 'No se pudo cargar el pedido.');
        this.cargando.set(false);
      },
    });
  }
}
