# DESIGN.md — Sistema de diseno de GestionPedidos

Fuente de verdad del diseno del proyecto. Lo leen los agentes (Claude Code) y las personas
para que la interfaz se construya siempre con los mismos tokens y patrones, haya o no Figma.

## Principios

- **Tokens primero.** Ningun color, espacio o tamano se escribe a fuego en un componente:
  sale de `frontend/src/styles/_tokens.scss`.
- **Componentes standalone + Signals.** Angular moderno: `standalone: true`, estado con
  `signal()`, inyeccion con `inject()`, control de flujo `@if` / `@for`.
- **Castellano.** Identificadores, rutas y textos de interfaz en castellano (ASCII, sin tildes
  ni enes en el codigo).

## Tokens

Definidos como variables SCSS y expuestos como custom properties CSS en `_tokens.scss`.

### Color
| Token | Valor | Uso |
|---|---|---|
| `primario` | `#0d6efd` | acciones principales, enlaces |
| `superficie` | `#ffffff` | fondo de tarjetas y paneles |
| `superficie-suave` | `#f5f7fa` | fondo de pagina |
| `texto` | `#1f2937` | texto principal |
| `texto-suave` | `#6b7280` | texto secundario |
| `borde` | `#e5e7eb` | separadores y bordes |
| `exito` | `#16a34a` | confirmaciones |
| `aviso` | `#f59e0b` | advertencias |
| `peligro` | `#dc2626` | errores y acciones destructivas |

### Espaciado
Escala de 4 px: `espacio-1` (4) · `espacio-2` (8) · `espacio-3` (12) · `espacio-4` (16) ·
`espacio-6` (24) · `espacio-8` (32).

### Radios
`radio-sm` (4) · `radio-md` (8) · `radio-lg` (12).

### Tipografia
Familia base `system-ui`; tamano base 14 px; alto de linea 1.5.

## Patrones de componente

- **Listado** (`pedidos-lista`): titulo `h1`, estados de carga / error / vacio explicitos,
  lista de enlaces al detalle.
- **Detalle** (`pedido-detalle`): enlace de vuelta, cabecera con el identificador, datos del
  pedido y tabla de lineas.
- Los estados de **carga**, **error** y **vacio** son obligatorios en cualquier vista que
  cargue datos del backend.

## Como lo usan los agentes

Al generar o modificar una vista, Claude Code debe:
1. Leer este fichero y `_tokens.scss` antes de escribir estilos.
2. Consumir tokens con `var(--token)`, nunca valores a fuego.
3. Respetar el patron standalone + Signals + control de flujo `@if`/`@for`.
4. Mantener los textos de interfaz en castellano.
