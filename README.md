# CCDEVNA — App de ejemplo

Proyecto de ejemplo del curso **Claude Code para devs .NET + Angular**. Es el lienzo sobre el
que se practican, a lo largo del curso, los skills, los subagentes, los hooks y la integracion
con el diseno usando Claude Code.

No es un repo de testing: es una app **.NET 10 + Angular 19** de gestion de pedidos, en castellano,
sobre la que el agente trabaja durante las diez horas del curso.

## Que hay aqui

- `gestionpedidos/` — la solucion completa:
  - `src/` — backend .NET (Dominio, Aplicacion con CQRS/MediatR, Infraestructura con EF Core, Api).
  - `tests/` — proyecto de pruebas (se rellena durante el modulo 5).
  - `frontend/` — cliente Angular 19 (standalone + Signals).
  - `DESIGN.md` — sistema de diseno (tokens + patrones).
  - `CLAUDE.md` — guia del proyecto para Claude Code.

## Ramas

- `starter` — punto de partida del curso: lo que clonas para empezar.
- `main` — referencia.

## Arranque rapido

```bash
# Backend
dotnet build gestionpedidos/GestionPedidos.slnx
dotnet run --project gestionpedidos/src/GestionPedidos.Api

# Frontend
cd gestionpedidos/frontend
npm install
npm start
```

Stack: .NET 10 · ASP.NET Core · EF Core 10 · MediatR · FluentValidation · Angular 19 ·
xUnit + NSubstitute + AwesomeAssertions.
