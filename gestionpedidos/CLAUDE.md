# GestionPedidos — guia para Claude Code

App de ejemplo del curso **Claude Code para devs .NET + Angular**. Backend .NET 10 + Angular 19.
Es el lienzo sobre el que se practican skills, subagentes, hooks y diseno a lo largo del curso.

## Que es esto

Una API de gestion de pedidos (arquitectura por capas + CQRS con MediatR) y un frontend Angular
que la consume. Dominio: pedidos, lineas, clientes.

## Stack

- **.NET 10**, C# 13, ASP.NET Core (API), EF Core 10 (InMemory).
- **MediatR** para comandos/consultas (CQRS), **FluentValidation** para validacion.
- **Angular 19**: componentes standalone, Signals, `inject()`, control de flujo `@if`/`@for`.
- **Pruebas**: xUnit + NSubstitute + AwesomeAssertions; integracion con `WebApplicationFactory`.

## Estructura

```
gestionpedidos/
  src/
    GestionPedidos.Dominio/          # entidades, enums (sin dependencias)
    GestionPedidos.Aplicacion/       # comandos, consultas, manejadores, validadores, abstracciones
    GestionPedidos.Infraestructura/  # EF Core, repositorios, servicios, reloj
    GestionPedidos.Api/              # controllers, Program.cs
  tests/
    GestionPedidos.Tests/            # pruebas (se generan durante el curso)
  frontend/                          # Angular 19
  DESIGN.md                          # sistema de diseno (tokens + patrones)
```

## Convenciones

- **Codigo en castellano.** Identificadores, namespaces, rutas y textos en castellano, en ASCII
  (sin tildes ni enes). Los terminos de framework que exige .NET se mantienen (p. ej. el sufijo
  `Controller`, `IRequestHandler`).
- **Nombres del dominio**: `Pedido`, `LineaPedido`, `Cliente`, `EstadoPedido`
  (Pendiente/Confirmado/Enviado/Entregado/Cancelado).
- **Naming de clases**: comando `CrearPedidoComando`, manejador `CrearPedidoManejador`,
  consulta `ObtenerPedidosConsulta`, validador `CrearPedidoValidador`, repositorio
  `RepositorioPedidos` / interfaz `IRepositorioPedidos`.
- **Inyeccion de dependencias siempre**; nada de instanciar servicios a mano.
- **La fecha se inyecta** via `IReloj`, nunca `DateTime.Now` a fuego.

## Convenciones de pruebas

- Framework: **xUnit** (no MSTest, no NUnit).
- Mocks: **NSubstitute**.
- Aserciones: **AwesomeAssertions** (fork libre Apache 2.0 de FluentAssertions; misma API `.Should()`).
- Naming: `MetodoBajoPrueba_Escenario_ResultadoEsperado`.
- Estructura Preparar-Actuar-Comprobar; mocks solo para dependencias externas.
- Nada de probar getters triviales ni metodos privados; nada de pruebas que solo comprueban
  que un metodo devuelve lo que su mock dijo.

## Comandos

- Compilar: `dotnet build gestionpedidos/GestionPedidos.slnx`
- Probar: `dotnet test gestionpedidos/GestionPedidos.slnx`
- API: `dotnet run --project gestionpedidos/src/GestionPedidos.Api`
- Frontend: `cd gestionpedidos/frontend && npm start`

## Diseno

Antes de tocar la interfaz, leer `DESIGN.md` y `frontend/src/styles/_tokens.scss`. Los estilos
consumen tokens con `var(--token)`; nada de colores ni espacios a fuego.
