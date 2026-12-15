# Avance 2 del proyecto integrador — Calificación 8

**Proyecto:** Sistema-Pasajes (venta y reserva de pasajes)
**Repositorio:** https://github.com/yoarit/Sistema-Pasajes
**Integrantes:** Miguel Fuentes Choque, Julio Arística

---

## 1. Lista de pruebas

### Pruebas unitarias (xUnit)

| # | Archivo | Nombre | Tipo |
|---|---------|--------|------|
| 1 | CatalogoTests.cs | GuardaBus | Fact |
| 2 | CatalogoTests.cs | RechazaCapacidadInvalida | Fact |
| 3 | CatalogoTests.cs | RechazaPlacaDuplicada | Fact |
| 4 | CatalogoTests.cs | GuardaRuta | Fact |
| 5 | CatalogoTests.cs | RechazaRutaMismaCiudad | Fact |
| 6 | CatalogoTests.cs | EditaYEliminaBus | Fact |
| 7 | ReservaTests.cs | ExcluyeOcupados | Fact |
| 8 | ReservaTests.cs | BusLleno | Fact |
| 9 | ReservaTests.cs | BusVacio | Fact |
| 10 | ReservaTests.cs | CapacidadInvalida (0, 81) | Theory |
| 11 | ReservaTests.cs | **OcupadoFueraDeRango** (TDD ciclo 1) | Fact |
| 12 | VentasTests.cs | VentaUsaPrecioDeRuta | Fact |
| 13 | VentasTests.cs | NoPermiteAsientoDuplicado | Fact |
| 14 | VentasTests.cs | NoPermiteAsientoFueraDeCapacidad | Fact |
| 15 | VentasTests.cs | CancelacionLiberaAsiento | Fact |
| 16 | VentasTests.cs | DniInvalido | Fact |

**Total: 28 ejecuciones** (16 métodos, con expansiones Theory)

### Pruebas con mock (Moq)

| # | Archivo | Nombre | Tipo |
|---|---------|--------|------|
| 1 | CatalogoMockTests.cs | CapacidadValida (1, 80) | Theory |
| 2 | CatalogoMockTests.cs | CapacidadInvalida (0, 81) | Theory |
| 3 | CatalogoMockTests.cs | ConsultaBuses | Fact |
| 4 | CatalogoMockTests.cs | PrecioInvalido (0, 10000.01, 1.001) | Theory |
| 5 | CatalogoMockTests.cs | **PlacaMalFormada** (TDD ciclo 2) | Theory |

---

## 2. Pipeline en verde

**Acción:** ci1 — run #8
**URL:** https://github.com/yoarit/Sistema-Pasajes/actions/runs/49438788317
**Estado:** success (verde) en rama `main`
**Commit:** b687c52

> **[CAPTURA AQUÍ]:** pestaña Actions de GitHub mostrando el check verde en main.
> *Qué se ve:* ejecución de ci1 en verde. *Corresponde a:* run #8, commit b687c52.

---

## 3. Reporte de cobertura

**Líneas:** 95.69% (89/93 cubiertas)
**Ramas:** 87.14% (61/70 cubiertas)
**Artefacto:** `reporte-cobertura` en el run #8 (189 KB)

> **[CAPTURA AQUÍ]:** Summary.txt o panel de cobertura del artefacto.
> *Qué se ve:* line-rate y branch-rate. *Corresponde a:* run #8, artefacto reporte-cobertura.

---

## 4. Ciclos TDD

### Ciclo 1 — Asiento ocupado fuera de rango (`Reserva.Disponibles`)

**Regla nueva:** si la lista de asientos ocupados contiene valores fuera de `[1, capacidad]`, se lanza `ArgumentException` (antes se ignoraban en silencio).

| Paso | Commit | Enlace |
|------|--------|--------|
| Rojo (prueba falla) | `d1a8107` test: asiento ocupado fuera de rango falla | https://github.com/yoarit/Sistema-Pasajes/commit/d1a8107 |
| Verde (código mínimo) | `1b5144d` feat: validar rango de asientos ocupados | https://github.com/yoarit/Sistema-Pasajes/commit/1b5144d |
| Refactor | `2877b7e` refactor: extraer validacion de asientos en Reserva | https://github.com/yoarit/Sistema-Pasajes/commit/2877b7e |

**Qué cambió:** En rojo se añadió el test `OcupadoFueraDeRango` con asientos `0` y `99`, que fallaba porque `Disponibles` no validaba el rango. En verde se añadió la comprobación `ocupados.Any(a => a < 1 || a > capacidad)`. En refactor se extrajeron los métodos `ValidarCapacidad` y `ValidarAsientosOcupados` sin cambiar el comportamiento (25 pruebas siguen en verde).

> **[CAPTURA AQUÍ]:** los 3 commits en el historial, rotulados rojo/verde/refactor.

### Ciclo 2 — Formato de placa (`Catalogo.GuardarBus`)

**Regla nueva:** la placa debe cumplir el formato `ABC-123` (3 letras, guion, 3 dígitos) tras normalizar a mayúsculas.

| Paso | Commit | Enlace |
|------|--------|--------|
| Rojo (prueba falla) | `1136187` test: placa mal formada falla | https://github.com/yoarit/Sistema-Pasajes/commit/1136187 |
| Verde (código mínimo) | `1e59787` feat: validar formato de placa ABC-123 | https://github.com/yoarit/Sistema-Pasajes/commit/1e59787 |
| Refactor | `b687c52` refactor: extraer regex de formato de placa | https://github.com/yoarit/Sistema-Pasajes/commit/b687c52 |

**Qué cambió:** En rojo se añadió el test `PlacaMalFormada` con entradas `"123"`, `"abc123"` y `"A-1"`, que fallaba porque cualquier string no vacío era aceptado. En verde se validó con regex `^[A-Z]{3}-\d{3}$` tras trim/ToUpper. En refactor se extrajo la regex a un campo `FormatoPlaca` compilado (28 pruebas siguen en verde).

> **[CAPTURA AQUÍ]:** los 3 commits en el historial, rotulados rojo/verde/refactor.

---

## 5. Mock: Setup y Verify

**Dependencia aislada:** `ICatalogo` (interfaz de persistencia del catálogo de buses y rutas).

**Por qué:** la lógica de validación de `Catalogo` no debe depender de SQLite para probarse; al aislar la persistencia verificamos que una placa mal formada **nunca** llega a guardarse (`Verify(..., Times.Never)`), y que una válida se guarda exactamente una vez (`Times.Once`).

```csharp
// Ejemplo: PlacaMalFormada — Setup implícito + Verify Never
var datos = new Mock<ICatalogo>();
var servicio = new Catalogo(datos.Object);
Assert.Throws<ArgumentException>(() => servicio.GuardarBus(new Bus(0, placa, 40)));
datos.Verify(d => d.GuardarBus(It.IsAny<Bus>()), Times.Never);
```

**Diferencia stub vs mock:** un *stub* solo devuelve datos predefinidos (p. ej. `Setup(...).Returns(...)`); un *mock* además **verifica interacciones** (`Verify`), comprobando que se llamó (o no) y cuántas veces. En este proyecto usamos mocks porque nos interesa probar que la validación corta el flujo antes de tocar la persistencia.

> **[CAPTURA AQUÍ]:** `CatalogoMockTests.cs` con Setup y Verify visibles (líneas 9-16 o 37-46).
> *Qué se ve:* Setup/Verify de Moq. *Corresponde a:* archivo en main, commit b687c52.

---

## 6. Resultado esperado por componente (rúbrica)

| Componente | Puntos | Evidencia |
|---|---|---|
| Pruebas unitarias con xUnit | 6 | 28 pruebas, AAA, válidos/límite/inválidos, todas pasan en vivo |
| Mocks con Moq | 4 | 5 métodos con Setup + Verify, dependencia `ICatalogo` aislada |
| TDD evidenciado | 5 | 2 ciclos × 3 commits separados (rojo/verde/refactor) |
| Pipeline y cobertura | 3 | ci1 verde en main; 95.69% líneas, 87.14% ramas |
| Dominio individual y equipo | 2 | Commits de todos los integrantes; pregunta individual |
| **Total** | **20** | |
