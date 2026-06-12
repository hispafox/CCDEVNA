import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'pedidos',
  },
  {
    path: 'pedidos',
    loadComponent: () =>
      import('./pedidos/pedidos-lista.component').then(m => m.PedidosListaComponent),
  },
  {
    path: 'pedidos/:id',
    loadComponent: () =>
      import('./pedidos/pedido-detalle.component').then(m => m.PedidoDetalleComponent),
  },
];
