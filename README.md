# SistemaPasajes - avance 3
Sistema de escritorio C# WinForms, .NET 8, Minimal API y SQLite. Catálogo de buses y rutas, viajes, pasajeros, venta, cancelación e historial. Acceso local con dos roles.

**Integrantes:** Miguel Fuentes Choque, Julio Arística

## Ejecutar
Visual Studio 2022 con desarrollo de escritorio .NET y ASP.NET, SDK .NET 8. Abrir SistemaPasajes.sln. En PowerShell desde la carpeta de la solución:

```powershell
$env:PASAJES_ADMIN_CLAVE = Read-Host "Clave de administrador para la demostracion"
$env:PASAJES_VENDEDOR_CLAVE = Read-Host "Clave de vendedor para la demostracion"
dotnet run --project Pasajes.API
```
En otra terminal:
```powershell
dotnet run --project Pasajes.Desktop
```
Ingresar con usuario admin o vendedor y su clave configurada. No compartir claves en GitHub. API local 127.0.0.1:5080. La base anterior se conserva en %LOCALAPPDATA%/SistemaPasajes/pasajes.db; las tablas nuevas se crean automáticamente. Hacer copia de respaldo antes de actualizar.

Registrar bus y ruta, programar viaje futuro, registrar pasajero de prueba y vender asiento. Cancelar desde el historial si corresponde. Administrador gestiona catálogo y viajes; vendedor registra pasajeros y ventas. No hay administración de cuentas ni pagos externos. API de demostración local, no desplegar públicamente.

```powershell
dotnet test Pasajes.Tests
```
28 pruebas (unitarias, integración SQLite y con mock Moq), todas en verde. Revisar Documentacion/avance-02.md y Documentacion/calificacion-8-avance2.md.

## Calificación 8 — Avance 2 (pruebas, mocks y TDD)
- **Pruebas:** 28 ejecuciones en `Pasajes.Tests` con xUnit; casos válidos, de límite e inválidos.
- **Mocks:** `CatalogoMockTests` aísla `ICatalogo` con Moq (`Setup` + `Verify`).
- **TDD:** 2 ciclos rojo/verde/refactor en commits separados:
  - Ciclo 1: asiento ocupado fuera de rango en `Reserva.Disponibles` (`d1a8107` → `1b5144d` → `2877b7e`).
  - Ciclo 2: formato de placa ABC-123 en `Catalogo.GuardarBus` (`1136187` → `1e59787` → `b687c52`).
- **Pipeline:** `ci1` en GitHub Actions, verde en `main`.
- **Cobertura:** 95.69% líneas (89/93), 87.14% ramas (61/70).

```powershell
dotnet test Pasajes.Tests --collect "XPlat Code Coverage" --logger trx --results-directory TestResults
```
En Actions, artefacto `reporte-cobertura` con HTML y Summary.txt. Evidencias en Documentacion/calificacion-8-avance2.md.
