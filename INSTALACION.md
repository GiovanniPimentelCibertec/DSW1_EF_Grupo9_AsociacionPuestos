# Cómo instalar y ejecutar el proyecto

Guía para levantar el sistema en tu computadora. Toma unos 10 minutos.

## 1. Lo que necesitas instalado

| Programa | Para qué | Dónde se consigue |
|---|---|---|
| .NET SDK 8 (o 9) | compilar y ejecutar | https://dotnet.microsoft.com/download |
| SQL Server Express (2019 o 2022) | la base de datos | https://www.microsoft.com/sql-server/sql-server-downloads |
| SQL Server Management Studio (SSMS) | ejecutar el script de la base | https://aka.ms/ssmsfullsetup |
| Visual Studio 2022 (opcional) | si prefieres abrirlo ahí | con la carga "Desarrollo de ASP.NET y web" |

Para comprobar que tienes .NET, abre una terminal y escribe:

```
dotnet --list-sdks
```

Tiene que salir una versión 8.x o 9.x.

## 2. Descomprimir

Descomprime el zip en una carpeta **local**, por ejemplo `C:\Proyectos\AsociacionPuestos`.

No lo ejecutes desde Google Drive, OneDrive o una USB: el sincronizador bloquea los archivos al compilar.

## 3. Crear la base de datos

**Con SSMS (lo más fácil):**

1. Abre SSMS y conéctate a tu servidor. Normalmente es `localhost\SQLEXPRESS` con "Autenticación de Windows".
2. Menú Archivo > Abrir > Archivo y elige `BDASOCIACION2026.sql`.
3. Presiona **Ejecutar** (F5).
4. Al final debe salir "Comandos completados correctamente". Se crea la base `BDASOCIACION2026` con tablas, procedimientos y datos de prueba.

**Con la terminal (otra opción):**

```
sqlcmd -S localhost\SQLEXPRESS -E -C -I -f 65001 -i BDASOCIACION2026.sql
```

Ojo: el script borra la base `BDASOCIACION2026` si ya existía y la crea de nuevo. Sirve también para dejar los datos como al inicio.

## 4. Revisar la cadena de conexión

Abre `AsociacionPuestos/appsettings.json` y mira `CadenaConexion`:

```json
"CadenaConexion": "Server=localhost\\SQLEXPRESS;Database=BDASOCIACION2026;Integrated Security=true;TrustServerCertificate=true"
```

Cambia solo la parte de `Server` si tu servidor se llama distinto (es el mismo nombre con el que entras en SSMS):

| Si en SSMS entras con... | Pon en `Server=` |
|---|---|
| `localhost\SQLEXPRESS` | `localhost\\SQLEXPRESS` (ya está así) |
| `localhost` o `.` | `localhost` |
| `MIPC\SQLEXPRESS` | `MIPC\\SQLEXPRESS` |

En el JSON la barra invertida va doble (`\\`).

Si usas usuario y clave de SQL Server (por ejemplo `sa`) en vez de Windows, reemplaza `Integrated Security=true` por `User Id=sa;Password=tu_clave`.

## 5. Ejecutar

**Desde la terminal**, en la carpeta donde descomprimiste (donde está el `.sln`):

```
dotnet run --project AsociacionPuestos --launch-profile http
```

La primera vez demora un poco porque descarga los paquetes. Cuando salga `Now listening on: http://localhost:5260`, ya está.

**Desde Visual Studio:**

1. Abre `AsociacionPuestos.sln`.
2. Arriba, junto al botón verde de ejecutar, elige el perfil **http** (no https ni IIS Express).
3. Presiona F5.

Luego abre en el navegador: **http://localhost:5260**

## 6. Entrar

En la pantalla de login, abajo, están los usuarios de prueba y dos botones para entrar directo como **admin** o como **cajero**.

| Perfil | Qué puede hacer |
|---|---|
| Administrador | todo: socios, puestos, conceptos, generar deudas, pagos, reportes |
| Cajero | consultar deudas, registrar pagos, reportes y consulta gRPC |

Otras direcciones útiles:

- API con Swagger: http://localhost:5260/swagger
- El servicio gRPC corre en el puerto 5261. No se abre en el navegador; lo usa la pantalla "Consulta gRPC".

Para probar los avisos en tiempo real (SignalR): abre dos navegadores distintos (por ejemplo Chrome y Edge), entra en los dos y registra un pago en uno. En el otro aparece el aviso.

## 7. Si algo falla

| Problema | Solución |
|---|---|
| Al iniciar sesión sale error de base de datos | La base no se creó o el `Server=` de la cadena está mal. Revisa los pasos 3 y 4. |
| `address already in use` o puerto ocupado | Ya hay otra copia corriendo. Ciérrala (Ctrl+C en su terminal) o reinicia la PC. |
| `dotnet` no se reconoce | Falta instalar el .NET SDK o reabrir la terminal después de instalarlo. |
| La consulta gRPC dice que el servicio no respondió | El puerto 5261 está ocupado o bloqueado. Revisa que nada más lo use. |
| Los nombres salen con símbolos raros (MarÃa) | El script se ejecutó con otra codificación. Vuelve a ejecutarlo desde SSMS o con `-f 65001`. |

Para detener el sistema: Ctrl+C en la terminal, o el botón de detener en Visual Studio.
