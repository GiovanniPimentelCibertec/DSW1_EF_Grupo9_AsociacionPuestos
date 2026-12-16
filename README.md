# Asociación de Comerciantes - Trabajo final DSW1 (Grupo 9)

Sistema para una asociación de comerciantes: socios, puestos, conceptos de cobro, deudas, pagos y reportes. También tiene Web API REST, un servicio gRPC y avisos en tiempo real con SignalR.

## Tecnologías

- ASP.NET Core MVC (.NET 8)
- ADO.NET con `Microsoft.Data.SqlClient` 7.1.2 y procedimientos almacenados
- SQL Server
- Bootstrap 5 y jQuery (AJAX)
- Web API, gRPC y SignalR en el mismo proyecto

## Cómo ejecutarlo

La guía paso a paso, con requisitos y solución de problemas, está en [INSTALACION.md](INSTALACION.md). En resumen:

1. Ejecutar el script `BDASOCIACION2026.sql` en SQL Server. Crea la base, las tablas, los procedimientos y datos de prueba.

   ```
   sqlcmd -S localhost\SQLEXPRESS -E -C -I -f 65001 -i BDASOCIACION2026.sql
   ```

2. Revisar la cadena de conexión en `AsociacionPuestos/appsettings.json` (`CadenaConexion`).
3. Ejecutar el proyecto:

   ```
   dotnet run --project AsociacionPuestos --launch-profile http
   ```

4. Abrir `http://localhost:5260`.

El sitio usa el puerto 5260 y el servicio gRPC el 5261 (gRPC necesita HTTP/2, por eso va en otro puerto). Los dos se configuran en la sección `Kestrel` de `appsettings.json`.

## Usuarios de prueba

| Usuario | Clave | Perfil |
|---|---|---|
| admin | admin123 | Administrador: ve todo |
| cajero | cajero123 | Cajero: deudas, pagos, reportes y consulta gRPC |

## Estructura

```
AsociacionPuestos/
  Controllers/        controladores MVC (pantallas)
  Controllers/Api/    Web API REST (socios, puestos, deudas)
  Repositorios/       acceso a datos con ADO.NET, una interfaz y una clase por tabla
  Models/             clases del modelo
  Services/           servicio gRPC
  Protos/             contrato consulta.proto
  Hubs/               hub de SignalR
  Views/              vistas Razor con Bootstrap
  wwwroot/js/         pago.js (AJAX) y notificaciones.js (SignalR)
BDASOCIACION2026.sql  base de datos
```

## Qué hace cada requisito

| RF | Dónde está |
|---|---|
| RF01 Socios | Menú Socios: registrar, buscar, ver y editar |
| RF02 Puestos | Menú Puestos. El propietario puede ser un socio o la propia asociación |
| RF03 Conceptos | Menú Conceptos. Se crean desde la pantalla, no están en el código |
| RF04 Deuda a un puesto | Deudas > Generar a un puesto. Cada concepto marcado es un ítem aparte |
| RF05 Deuda masiva | Deudas > Generar masiva |
| RF06 Consultar deudas | Deudas > Consultar, con filtros por puesto, periodo y estado |
| RF07 Pagos | Registrar pago. Se marcan ítems y se pagan completos, no hay pagos parciales |
| RF08 No pagar dos veces | `usp_RegistrarPago` usa transacción y la tabla `PagoDetalle` tiene UNIQUE en `IdDeuda` |
| RF09 Reporte de caja | Reportes > Reporte de caja, entre dos fechas |
| RF10 Deudas por socio | Reportes > Deudas por socio: puestos, pendientes y pagos |
| RF11 Web API | `/api/socios`, `/api/puestos`, `/api/deudas`. Se pueden probar en `/swagger` |
| RF12 gRPC | Menú Consulta gRPC. La página llama al servicio `ConsultaPuesto` |
| RF13 SignalR | Aviso a todos los usuarios conectados al registrar un pago o una deuda masiva |
| RF14 Concurrencia | Transacciones y bloqueo `UPDLOCK` en el pago y en la generación de deudas |
| RF15 Despliegue | Pendiente |

## Endpoints de la API

Los GET son públicos. Los POST y PUT piden haber iniciado sesión como administrador: sin sesión responden 401 y con el cajero 403. Para probarlos, iniciar sesión en el sistema y abrir `/swagger` en el mismo navegador.

| Método | Ruta | Uso |
|---|---|---|
| GET | /api/socios?filtro= | Lista de socios |
| GET | /api/socios/{id} | Un socio |
| GET | /api/socios/{id}/puestos | Puestos de un socio |
| POST | /api/socios | Registrar socio |
| PUT | /api/socios/{id} | Editar socio |
| GET | /api/puestos?filtro= | Lista de puestos |
| GET | /api/puestos/{id} | Un puesto |
| POST | /api/puestos | Registrar puesto (sin `idSocio` queda de la asociación) |
| PUT | /api/puestos/{id} | Editar puesto |
| GET | /api/deudas?estado=&periodo=&filtro= | Lista de deudas |
| GET | /api/deudas/{id} | Una deuda |
| GET | /api/deudas/pendientes/{idPuesto} | Deudas pendientes de un puesto |
| POST | /api/deudas | Generar deudas (`idsPuestos`, `idsConceptos`, `periodo`) |
