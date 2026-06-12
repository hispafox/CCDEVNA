import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { RouterLink } from '@angular/router';

interface PedidoResumen {
  id: number;
  clienteId: number;
  estado: number;
  total: number;
  creadoEn: string;
}

@Component({
  selector: 'app-pedidos-lista',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <section style="padding: var(--espacio-6);">
      <h1>Pedidos</h1>

      @if (cargando()) {
        <p>Cargando…</p>
      } @else if (error()) {
        <p style="color: var(--color-peligro);">{{ error() }}</p>
      } @else {
        <ul>
          @for (pedido of pedidos(); track pedido.id) {
            <li>
              <a [routerLink]="['/pedidos', pedido.id]">
                Pedido #{{ pedido.id }} — cliente {{ pedido.clienteId }} — {{ pedido.total | number:'1.2-2' }}
              </a>
            </li>
          } @empty {
            <li>Todavia no hay pedidos.</li>
          }
        </ul>
      }
    </section>
  `,
})
export class PedidosListaComponent implements OnInit {
  private readonly http = inject(HttpClient);

  readonly pedidos = signal<PedidoResumen[]>([]);
  readonly cargando = signal(true);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.http.get<PedidoResumen[]>('/api/pedidos').subscribe({
      next: datos => {
        this.pedidos.set(datos);
        this.cargando.set(false);
      },
      error: err => {
        this.error.set(err?.message ?? 'No se pudieron cargar los pedidos.');
        this.cargando.set(false);
      },
    });
  }
}
