# NEXUS

**Versión candidata:** `v1.0.0-rc.1`  
**Estado:** Preparación para pruebas externas  
**Plataforma de la versión gráfica:** Windows

## Descripción

El repositorio incluye dos versiones independientes del videojuego:

- **MisionUno:** aventura de consola desarrollada en C# con .NET 10. Incluye exploración, objetivos de misión, inventario y progresión.
- **Nexuss:** videojuego de exploración 2D desarrollado con Windows Forms y .NET Framework 4.7.2. Incluye un menú gráfico, criaturas, anomalías y formularios de jugadores.

Las dos versiones no están conectadas entre sí. La integración con SQL Server corresponde a `Nexuss`.

## Funcionalidades disponibles

### MisionUno

- Registro de cadete y selección de una realidad.
- Menú de misión con objetivos e información del personaje.
- Exploración de sectores y encuentros con entidades.
- Inventario, experiencia y subida de nivel.
- Objetivos relacionados con explorar, encontrar recursos y regresar al punto de extracción.

El progreso de esta versión se mantiene en memoria durante la ejecución y no se guarda en SQL Server.

### Nexuss

- Menú gráfico con opciones para nueva partida, continuar, consultar el bestiario e iniciar el juego.
- Exploración de un mundo 2D.
- Movimiento, carrera e interacción con criaturas y anomalías.
- Experiencia, niveles y misiones.
- Bestiario ilustrado.
- Formularios de jugadores con opciones de registro, selección, edición y eliminación, sujetos a la configuración de la base de datos.

El inventario aparece en el menú, pero todavía muestra un mensaje indicando que estará disponible próximamente.

## Requisitos

Para ejecutar la versión gráfica:

- Windows.
- .NET Framework 4.7.2 o un entorno compatible.
- SQL Server si se van a probar las funciones de jugadores y base de datos.

Para compilar los proyectos desde el código:

- Visual Studio con herramientas de desarrollo para Windows Forms y .NET Framework.
- .NET 10 SDK para compilar `MisionUno`.

## Instalación y ejecución

### Ejecutable de Nexuss

1. Descarga el instalador o paquete de publicación de NEXUS desde la sección **Releases**.
2. Si el paquete incluye `setup.exe`, ejecútalo para iniciar la instalación.
3. Si recibiste una carpeta publicada con un `.exe`, extrae y conserva la carpeta completa; después ejecuta el archivo `.exe` incluido.
4. Si la aplicación requiere guardar o consultar jugadores, configura primero el acceso a SQL Server según la sección siguiente.

No distribuyas únicamente el `.exe` si el paquete de publicación incluye otros archivos necesarios.

### Compilar Nexuss desde el código

1. Abre `Nexuss/Nexuss.csproj` en Visual Studio.
2. Selecciona la configuración `Release`.
3. Compila y ejecuta la aplicación desde Visual Studio o desde la carpeta de salida generada.

El archivo `Nexus.slnx` contiene una referencia a un proyecto externo ubicado en una ruta local. Para compilar el código incluido en este repositorio, abre los proyectos por separado.

### Ejecutar MisionUno desde el código

Desde una terminal abierta en la raíz del repositorio, ejecuta:

```powershell
dotnet run --project .\MisionUno\Nexus.csproj
```

Para generar una compilación Release:

```powershell
dotnet publish .\MisionUno\Nexus.csproj -c Release
```

## Configuración de la base de datos

El script disponible es [`NexusDB_SQLServer.sql`](NexusDB_SQLServer.sql). Crea la base de datos `NexusDB` y las tablas `Jugadores`, `Bestiario` y `RecordsCaza`.

La cadena de conexión de la versión gráfica está definida en `Nexuss/BaseDatos.cs`, dentro de `BaseDatos.CadenaConexion`. La configuración incluida apunta a un servidor local y utiliza autenticación integrada de Windows.

Para conectarse a otro servidor:

1. Instala SQL Server en el equipo que alojará la base.
2. Ejecuta `NexusDB_SQLServer.sql` desde SQL Server Management Studio.
3. Configura el acceso de red y autoriza a los usuarios que ejecutarán la aplicación.
4. Cambia la cadena de conexión en `Nexuss/BaseDatos.cs`.
5. Vuelve a compilar y publica la versión actualizada.

La conexión está definida en el código; no se puede cambiar editando un archivo externo junto al ejecutable. Para utilizar la aplicación desde otros equipos se necesita una instancia de SQL Server accesible por red y una compilación configurada para esa instancia.

### Limitación actual de la integración SQL

El script y el código de `Nexuss` no coinciden completamente:

- `BaseDatos.cs` llama a procedimientos almacenados como `usp_Jugador_Listar`, `usp_Jugador_Crear`, `usp_Jugador_Actualizar`, `usp_Jugador_Eliminar` y `usp_Partida_Reiniciar`.
- El script SQL incluido no crea esos procedimientos.
- Varias columnas que el código intenta leer no coinciden con las columnas definidas en la tabla `Jugadores`.
- El juego no guarda el estado de la partida en la base de datos ni restaura el estado exacto al continuar.

Por eso, ejecutar el script por sí solo no habilita correctamente las operaciones de base de datos. Antes de dar por listas las funciones de registro, CRUD y guardado, hay que alinear el esquema SQL y los procedimientos con el código, y probarlos.

## Datos de prueba

No se incluyen usuarios ni contraseñas predeterminados.

En el formulario de jugador de `Nexuss`, el rango de edad permitido actualmente es de 18 a 50 años. La creación y administración de jugadores depende de que la integración con SQL Server esté configurada y corregida.

No publiques contraseñas reales ni información sensible en GitHub.

## Pruebas recomendadas para QA

### MisionUno

- Ejecutar el juego desde una terminal.
- Registrar un cadete y seleccionar una realidad.
- Recorrer el menú, los objetivos y el inventario.
- Completar o abandonar una misión y observar el resultado.
- Cerrar y volver a abrir el programa para comprobar que el progreso no se conserva entre ejecuciones.

### Nexuss

- Instalar o ejecutar el paquete de publicación.
- Abrir el menú principal y probar las opciones disponibles.
- Revisar el bestiario y cerrar la ventana.
- Probar movimiento, carrera, diálogos e interacción durante el juego.
- Probar el registro, selección, edición y eliminación de jugadores después de corregir la integración SQL.
- Probar el comportamiento cuando SQL Server no esté disponible.
- Comprobar si el progreso se conserva al cerrar y volver a abrir el juego.

## Limitaciones y pendientes conocidos

1. Alinear el script SQL con el esquema y los procedimientos que utiliza `Nexuss/BaseDatos.cs`.
2. Implementar y verificar el guardado y la restauración del progreso de partida.
3. Completar la función de inventario del menú de `Nexuss`.
4. Corregir la referencia externa incluida en `Nexus.slnx` o actualizar la solución para que use proyectos del repositorio.
5. Verificar que el instalador o ejecutable publicado corresponda al código fuente actual.
6. Probar el acceso desde otro equipo después de configurar el servidor SQL y los permisos.

Registra los pendientes en **Issues** del repositorio con pasos para reproducirlos y el resultado esperado.

## Release Candidate

Esta versión corresponde a la primera candidata para pruebas externas:

`v1.0.0-rc.1`

El repositorio contiene dos versiones independientes del videojuego. La integración de SQL Server y la persistencia de las partidas de `Nexuss` siguen pendientes de corrección y verificación antes de considerarse funciones listas para una versión final.
