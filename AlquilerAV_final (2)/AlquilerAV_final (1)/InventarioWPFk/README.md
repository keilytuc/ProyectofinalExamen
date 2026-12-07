# Sistema de alquiler de equipos audiovisuales

Proyecto final de Desarrollo de Aplicaciones WPF. Aplicación de escritorio para una empresa de Tegucigalpa que alquila cámaras, proyectores, micrófonos, parlantes y accesorios.

Tecnologías: C# WPF (.NET 10), CommunityToolkit.Mvvm, Entity Framework Core, SQL Server LocalDB, ClosedXML (Excel) y QuestPDF (PDF, licencia Community).

## Requisitos

- Windows 10 u 11
- Visual Studio 2022/2026 con "Desarrollo de escritorio de .NET"
- SQL Server Express LocalDB (viene con Visual Studio en "Almacenamiento y procesamiento de datos")

## Cómo ejecutar

1. Abrir `InventarioWPF.slnx`.
2. Compilar para que se descarguen los paquetes NuGet.
3. Ejecutar con F5. Al iniciar, la app aplica la migración (`Database.MigrateAsync()`) y crea la base `AlquilerAVDb` con datos de prueba (5 categorías, 11 equipos y 5 clientes).

La cadena de conexión está en `appsettings.json` con el nombre `Alquiler`.

Para crear una migración nueva (las migraciones están en `Data/Migrations`):

```
Add-Migration NombreDelCambio -OutputDir Data/Migrations
```

## Estructura

- `Models`: entidades (Equipo, Categoria, Cliente, Alquiler, AlquilerDetalle, Devolucion, DevolucionDetalle)
- `Data`: DbContext, fábrica para migraciones, datos de prueba y migraciones
- `DTO`: clases para mostrar y para crear/actualizar
- `Repositories`: acceso a datos con EF Core (interfaces y clases)
- `Services`: reglas de negocio, Excel y PDF (interfaces y clases)
- `ViewModels`: un ViewModel por pantalla
- `Views`: pantallas en XAML

## Reglas de negocio importantes

- El código de equipo es único, la tarifa debe ser mayor que 0 y la cantidad no puede ser negativa.
- Solo se alquila a clientes activos, con al menos un equipo y fecha de entrega menor o igual a la de devolución.
- No se puede alquilar más de lo disponible. Si el mismo equipo se agrega dos veces, se suman las cantidades.
- Importe = días × tarifa × cantidad (mínimo 1 día). La tarifa se guarda en el detalle del alquiler.
- Al confirmar un alquiler se descuenta el stock y se guarda todo en una transacción (`AlquilerRepository.GuardarConStockAsync`).
- Un equipo o cliente con alquileres no se borra, se desactiva.
- La devolución no puede ser mayor a lo pendiente y el stock solo sube con lo devuelto.
- Recargo por retraso = días de retraso × 20 % de la tarifa × unidades devueltas.

## Publicar e instalar

**1. Publicar:** doble clic en `publicar.bat` (o ejecutar el comando):

```
dotnet publish InventarioWPF/InventarioWPF.csproj -c Release -r win-x64 --self-contained true -o publish
```

`--self-contained true` incluye .NET dentro de la carpeta, así que el otro equipo no necesita instalarlo.

**2. Crear el instalador:** instalar [Inno Setup](https://jrsoftware.org/isinfo.php) (gratis), abrir `Instalador/InventarioWPF.iss` y presionar **Compilar**. Se genera `Instalador/Salida/InstalarAlquilerAV.exe`.

**3. En el otro equipo:**

1. Instalar SQL Server Express LocalDB (del instalador de SQL Server Express, opción *LocalDB*, archivo `SqlLocalDB.msi`).
2. Ejecutar `InstalarAlquilerAV.exe` (o copiar la carpeta `publish` y abrir `InventarioWPF.exe`).
3. Al abrir, la app crea la base sola. Si LocalDB no está, muestra un mensaje con los pasos para configurarla.
4. Para usar otro servidor SQL, cambiar la cadena `Alquiler` en `appsettings.json` (en el menú Inicio hay un acceso directo "Configurar base de datos").

## Pruebas de aceptación

| Prueba | Pasos | Resultado esperado |
| --- | --- | --- |
| 1 | Alquilar 3 de PRO-001 (hay 5) | Quedan 2 disponibles |
| 2 | Pedir 4 de PRO-001 (hay 2) | Se rechaza y no cambia el stock |
| 3 | Devolver 2 de las 3 unidades | Queda 1 pendiente, el stock sube 2 |
| 4 | Cambiar la tarifa de PRO-001 | El comprobante mantiene la tarifa anterior |
| 5 | Importar `Recursos/CatalogoEjemplo.xlsx` | 5 válidas y 12 rechazadas con su error |
| 6 | Cerrar y abrir la app | Los datos siguen guardados |
| 7 | Generar comprobante y reporte | Se abren los PDF con datos de la BD |
| 8 | Ejecutar la versión publicada en otra PC | La app abre o muestra cómo configurar la base |
