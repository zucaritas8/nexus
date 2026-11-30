# INFORME INTEGRADO — NEXUS Y PROYECTO SEMESTRAL

**Misiones 01, 02 y 03**  
**NEXUS:** videojuego de consola y proyecto Windows Forms, más su script SQL.  
**Proyecto semestral:** Pasanaku Digital, aplicación web.  
**Propósito:** revisión académica y solicitud preliminar de infraestructura para evaluación del docente.

> Las secciones están agrupadas por proyecto: primero NEXUS (sus tres misiones) y luego Pasanaku Digital (sus tres misiones). La revisión de código y scripts es estática; no se conectó a las bases ni se ejecutaron pruebas funcionales en el servidor.

> **Repositorio NEXUS informado:** [github.com/zucaritas8/nexus](https://github.com/zucaritas8/nexus). En el repositorio público revisado se observó `MisionUno`, pero no el proyecto Windows Forms ni el script SQL `NexusDB`. Por eso, los fragmentos 1–3 de la Misión 01 describen el código de `MisionUno`, mientras que las conclusiones de Windows Forms y SQL, las matrices de la Misión 02 y la propuesta de base de datos de la Misión 03 se basan en `nexus.zip` y `script.sql` proporcionados aparte. Si el informe se sube a GitHub, conviene agregar esos archivos al repositorio o conservar esta aclaración de fuentes.

# PARTE I — NEXUS

## MISIÓN 01 — Technical Assessment

### Contexto del proyecto

El repositorio público contiene el proyecto `MisionUno`; el ZIP de NEXUS proporcionado aparte contiene además el proyecto `Nexuss` de Windows Forms. En los archivos revisados, ambos proyectos no aparecen conectados entre sí:

- **MisionUno:** videojuego como aplicación de consola. La lógica principal está en `MisionUno/Program.cs`.
- **Nexuss:** aplicación Windows Forms con un formulario de inicio. El formulario no inicia el juego de consola.

Los fragmentos siguientes son ejemplos reales del código revisado. La integración C# con SQL Server se marca como pendiente en la aplicación aunque el script SQL incluya tablas y procedimientos.

### 1. Lógica de programación: variables, ciclos y condiciones

**Ubicación:** `MisionUno/Program.cs`, método `AgregarXP`, líneas 3866–3892.

```csharp
static void AgregarXP(int cantidad)
{
    mision.Experiencia += cantidad;

    while (mision.Experiencia >= 100)
    {
        mision.Experiencia -= 100;
        mision.NivelCadete++;
        VerificarHabilidades();
    }
}
```

**Qué hace e importancia:** suma experiencia y, cada vez que alcanza 100 puntos, sube el nivel, descuenta el umbral y revisa habilidades nuevas. El `while` permite subir más de un nivel si una sola recompensa supera varios umbrales. Es parte de la progresión del videojuego.

### 2. Arreglos o colecciones

**Ubicación:** `MisionUno/Program.cs`, clase `Inventario`, líneas 107–133.

```csharp
class Inventario
{
    private List<ObjetoInventario> objetos = new List<ObjetoInventario>();

    public void Agregar(string nombre, string tipo, int efecto)
    {
        for (int i = 0; i < objetos.Count; i++)
        {
            if (objetos[i].Nombre == nombre)
            {
                objetos[i].Cantidad++;
                return;
            }
        }
        objetos.Add(new ObjetoInventario(nombre, tipo, 1, efecto));
    }
}
```

**Qué hace e importancia:** guarda objetos en una `List<ObjetoInventario>`. Si el objeto ya existe, incrementa su cantidad; de lo contrario, lo agrega. La colección permite administrar el inventario sin crear una entrada repetida por cada unidad. El juego también usa `List<Criatura>`, `List<Realidad>` y una matriz `char[,]` para representar el mapa.

### 3. Programación orientada a objetos

**Ubicación:** `MisionUno/Program.cs`, clase `Personaje` (línea 7), clases derivadas `Robot` (48) y `Enemigo` (70), y combate en `ResolverAtaque` (3391).

```csharp
class Personaje
{
    public int Salud { get; protected set; }
    public int Defensa { get; protected set; }

    public virtual void RecibirDanio(int danio)
    {
        int danioReal = danio - Defensa;
        if (danioReal < 1) danioReal = 1;
        Salud -= danioReal;
        if (Salud < 0) Salud = 0;
    }
}

class Robot : Personaje
{
    public Robot() : base("R-07 Guardian", "Robot", 70, 8, false) { }
    public override string Analizar() =>
        "Robot de vigilancia. Su núcleo defensivo responde a cualquier amenaza directa.";
}
```

**Qué hace e importancia:** `Robot` y `Enemigo` heredan de `Personaje`; sus implementaciones de `Analizar()` pueden variar. La clase base concentra atributos y comportamiento común. Esto facilita extender personajes y mantener el sistema de combate.

### 4. Formularios y eventos en Windows Forms

**Ubicación:** `Nexuss/Form1.Designer.cs`, método `InitializeComponent`, líneas 29–52; `Nexuss/Form1.cs`; `Nexuss/Program.cs`.

```csharp
this.timer1 = new System.Windows.Forms.Timer(this.components);
this.BackgroundImage = global::Nexuss.Properties.Resources.fondoNexus;
this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
```

El arranque de la aplicación ejecuta el formulario `Inicio` con `Application.Run(new Inicio());`.

**Qué hace e importancia:** inicializa la ventana, centra y maximiza el formulario y establece la imagen de fondo. Es la base de la interfaz de escritorio.

**Estado y mejora pendiente:** la implementación es parcial. `Form1.cs` solo contiene el constructor; no se encontraron controladores `Click`, `Load` o `KeyDown`. El temporizador está declarado, pero no se configura. El formulario tampoco inicia el videojuego de consola. Se recomienda implementar botones de inicio/salida, sus eventos y una integración clara con el juego.

### 5. Integración de C# con SQL Server

**Ubicación revisada:** `MisionUno/Program.cs` y el proyecto `Nexuss`. No se encontró un fragmento C# de conexión a SQL Server: no aparecen `SqlConnection`, `SqlCommand` ni llamadas a los procedimientos del script.

El archivo externo `script.sql` contiene el esquema `NexusDB` y procedimientos almacenados —entre ellos `usp_Partida_Guardar` y `usp_Partida_Continuar`—, pero eso no demuestra que el videojuego los invoque.

**Estado:** mejora pendiente en la aplicación. El progreso del juego se mantiene en memoria y no hay evidencia de persistencia desde NEXUS. Se recomienda implementar una capa de datos o API, guardar estado y colecciones y restaurarlos al continuar una partida.

### Conclusión de la Misión 01 — NEXUS

El juego de consola demuestra lógica de control, colecciones y POO. Windows Forms está iniciado, pero aún no gestiona eventos ni se integra con el juego. La base de datos cuenta con un esquema y procedimientos SQL, pero la aplicación NEXUS no tiene acceso a ellos en el código revisado.

## MISIÓN 02 — Database Assessment

### Tablas identificadas

**Fuente:** `script.sql` entregado por separado; estas tablas no aparecen en el repositorio GitHub revisado.

`Realidad`, `Jugador`, `Partida`, `PartidaCriatura`, `PartidaAnomalia` y `Criatura`. El script incluye también la vista `vw_JugadorResumen` y procedimientos almacenados.

| Tabla | Create | Read | Update | Delete |
|---|---|---|---|---|
| Realidad | N/A — catálogo del sistema | Sí — referencia y vista resumen | N/A — catálogo estático | N/A — catálogo estático |
| Jugador | Sí — `usp_Jugador_Crear` | Sí — `usp_Jugador_Listar`, `usp_Jugador_Obtener` | Sí — `usp_Jugador_Actualizar` | Sí — `usp_Jugador_Eliminar` |
| Partida | Sí — se crea junto al jugador | Sí — `usp_Partida_Continuar` | Sí — `usp_Partida_Guardar` | Sí indirecto — al eliminar el jugador, la FK en cascada elimina la partida |
| PartidaCriatura | Sí — `usp_Criatura_Descubrir` | Sí — `usp_Partida_Continuar` | Sí — `usp_Criatura_Domesticar` | Sí — `usp_Partida_Reiniciar` elimina el progreso de criaturas |
| PartidaAnomalia | Sí — `usp_Anomalia_Registrar` | Sí — `usp_Partida_Continuar` | Sí — `usp_Anomalia_MarcarAnalizada` | Sí — `usp_Anomalia_Eliminar` y reinicio |
| Criatura | N/A — catálogo precargado | Sí — disponible para consultas del juego | N/A — catálogo estático | N/A — catálogo estático |

### Guardar y continuar una partida

- `usp_Partida_Guardar` actualiza nivel, experiencia, energía, conexión, realidad actual, sectores, tiempo y fecha de guardado.
- `usp_Partida_Continuar` devuelve el estado de partida, las criaturas y las anomalías en tres resultados.
- `usp_Jugador_Crear` crea al jugador y su partida en una transacción.
- `usp_Partida_Reiniciar` reinicia el progreso y limpia las colecciones relacionadas.

**Resultado de integración:** pendiente. Los procedimientos existen en SQL, pero el código de las aplicaciones NEXUS revisadas no contiene llamadas a ellos. No se verificó en ejecución que guardar o continuar funcione. Para darlo por implementado se debe conectar la aplicación, leer los tres resultados de continuación y restaurar el estado del juego.

### Mejoras pendientes de base de datos

1. Conectar NEXUS con SQL Server mediante una capa de datos o API.
2. Implementar y verificar el ciclo guardar → cerrar → continuar, incluyendo colecciones.
3. Agregar pruebas de integración para conexión, restricciones, transacciones y errores.
4. Definir si se necesita eliminar una fila de partida o si reiniciar el progreso satisface el requerimiento.

## MISIÓN 03 — Infrastructure Request

**Solicitud preliminar sujeta a revisión y autorización docente.** Estimación para un prototipo académico, uso de aula y carga baja.

| Recurso | Solicitud preliminar NEXUS |
|---|---|
| vCPU | 2 |
| RAM | 4 GB |
| Almacenamiento | 40 GB SSD virtual |
| Sistema operativo | Windows Server 2025 x64 |
| Motor | SQL Server 2025 (17.x) Express |
| Base de datos | `NexusDB`, compatibilidad 170 indicada por el script |

1. **Componentes en el servidor:** SQL Server y la base `NexusDB`. El script contiene tablas, relaciones, vista y procedimientos. SSMS puede usarse desde una estación de administración; no requiere instalarse en el servidor.
2. **Sistema y software:** Windows Server 2025 x64 y SQL Server 2025 Express. El script contiene rutas locales de archivos de datos que deberán adaptarse al volumen virtual antes de ejecutarlo. Microsoft indica compatibilidad de SQL Server 2025 con Windows Server 2019 o posterior. [Requisitos oficiales de SQL Server 2025](https://learn.microsoft.com/en-us/sql/sql-server/install/hardware-and-software-requirements-for-installing-sql-server-2025?view=sql-server-ver17)
3. **Recursos:** 2 vCPU, 4 GB RAM y 40 GB de almacenamiento.
4. **Motor y versión:** el script usa compatibilidad 170 y la ruta `MSSQL17`; esto apunta a SQL Server 2025 (17.x). Es una inferencia del script, no una verificación del servidor original.
5. **Conexión:** la aplicación de consola .NET 10 se ejecutaría en equipos Windows de los usuarios. La conexión SQL no está implementada, así que la VM alojaría la base para una futura integración, pero no habilita por sí sola guardar/continuar desde el videojuego. Al integrar, limitar TCP 1433 a la red de la API y administración; se recomienda no exponer SQL directamente a todos los clientes.
6. **Justificación:** el esquema de un prototipo pequeño y el uso previsto de baja concurrencia justifican recursos modestos. 2 vCPU y 4 GB reservan capacidad para Windows y Express; 40 GB cubren el sistema, base, logs y respaldos de laboratorio.

**Condición para usarlo como producto conectado:** implementar y comprobar las llamadas a `usp_Partida_Guardar` y `usp_Partida_Continuar` desde el juego o una API autenticada.

# PARTE II — PROYECTO SEMESTRAL: PASANAKU DIGITAL

## MISIÓN 01 — Technical Assessment

### Contexto

Pasanaku Digital es una aplicación web con frontend HTML/CSS/JavaScript, API ASP.NET Core en C# y SQL Server. La categoría Windows Forms no forma parte de su arquitectura web; se marca como no aplicable, no como un fallo de la aplicación.

### 1. Lógica de programación: condición y ciclo

**Ubicación:** `src/PasanakuAPI/PasanakuASPNET/Repositories/PasanakuRepository.cs`, método `CrearGrupoConMiembrosAsync`, líneas 124–169.

```csharp
if (req.IdsUsuariosOrdenados == null || req.IdsUsuariosOrdenados.Count < 2)
    return (false, "Un Pasanaku necesita al menos 2 participantes asignados.", 0);
```

**Qué hace e importancia:** valida que un grupo tenga al menos dos integrantes y recorre los usuarios para asignarles turnos. Evita crear un Pasanaku incompleto.

### 2. Arreglos o colecciones

**Ubicación:** `PasanakuRepository.cs`, método `ObtenerTodosLosUsuariosAsync`, líneas 75–96.

```csharp
public async Task<List<UsuarioSimpleDto>> ObtenerTodosLosUsuariosAsync()
{
    var lista = new List<UsuarioSimpleDto>();
    // Se leen filas de SQL Server y se agregan a la lista.
    while (await reader.ReadAsync())
    {
        lista.Add(new UsuarioSimpleDto
        {
            IdUsuario = reader.GetInt32(0),
            NombreCompleto = reader.GetString(1)
        });
    }
    return lista;
}
```

**Qué hace e importancia:** forma una lista de usuarios recuperados de la base de datos para que la API pueda devolverlos y el organizador los asigne a grupos.

### 3. Programación orientada a objetos

**Ubicación:** `PasanakuRepository.cs`, clase `PasanakuRepository`, líneas 6–14; inyección en `Controllers/PasanakuController.cs`, líneas 11–17.

```csharp
public class PasanakuRepository
{
    private readonly string _connectionString;

    public PasanakuRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("SqlServerConnection")
            ?? throw new InvalidOperationException("Cadena de conexión no configurada.");
    }
}
```

**Qué hace e importancia:** encapsula el acceso a datos en una clase repositorio. El controlador recibe el repositorio por inyección de dependencias, separando la API de las consultas SQL y facilitando el mantenimiento.

### 4. Formularios y eventos en Windows Forms

**Estado:** no aplica a la arquitectura implementada. Pasanaku es un sitio web y utiliza formularios web y eventos del navegador, no ventanas de Windows Forms. La interacción se resuelve con frontend JavaScript y rutas HTTP de la API. No se propone añadir Windows Forms al producto.

### 5. Integración de C# con SQL Server

**Ubicación:** `PasanakuRepository.cs`, método `RegistrarPagoCicloActualAsync`, líneas 255–299.

```csharp
string sqlInsert = @"
    INSERT INTO Pagos (ID_Grupo, ID_Usuario, Monto, FechaPago, CicloCorrespondiente)
    VALUES (@IdGrupo, @IdUsuario, @Monto, GETDATE(), @Ciclo);";

using var cmdInsert = new SqlCommand(sqlInsert, conn);
cmdInsert.Parameters.AddWithValue("@IdGrupo", idGrupo);
cmdInsert.Parameters.AddWithValue("@IdUsuario", idUsuario);
cmdInsert.Parameters.AddWithValue("@Monto", montoCuota);
cmdInsert.Parameters.AddWithValue("@Ciclo", cicloActual);
await cmdInsert.ExecuteNonQueryAsync();
```

**Qué hace e importancia:** registra un pago en SQL Server usando parámetros para los valores. Es una operación central del producto porque actualiza el estado de aportes del ciclo.

### Conclusión de la Misión 01 — Pasanaku Digital

El proyecto demuestra lógica, colecciones, orientación a objetos e integración C# con SQL Server. Windows Forms no corresponde porque la interfaz es web. El ejemplo de código confirma la implementación en el repositorio, pero no sustituye una prueba conectada a la base de datos.

## MISIÓN 02 — Database Assessment

### Tablas identificadas

`Usuarios`, `Grupos`, `Miembros_Grupo` y `Pagos`.

| Tabla | Create | Read | Update | Delete |
|---|---|---|---|---|
| Usuarios | Sí — registro desde la API | Sí — login y listado | Pendiente — no se encontró ruta de edición | Pendiente — no se encontró ruta de eliminación |
| Grupos | Sí — creación transaccional con miembros | Sí — listado y dashboard | Sí — avance de ciclo y estado al cerrar turno | Pendiente — no se encontró ruta de eliminación |
| Miembros_Grupo | Sí — se crean junto al grupo | Sí — dashboard | Sí — marca de cobro al cerrar turno | Pendiente — no se encontró ruta de eliminación |
| Pagos | Sí — registro por ciclo | Sí — estado y pagos del ciclo en el dashboard | N/A — se conserva como historial | N/A — conviene conservar historial; definir reverso auditable si se necesita corregir |

### Estado de integración

`PasanakuRepository` utiliza `Microsoft.Data.SqlClient` y contiene consultas y escrituras para usuarios, grupos, miembros y pagos. La creación del grupo y sus miembros usa una transacción. El cierre de turno verifica que todos hayan pagado y luego actualiza el turno o finaliza el grupo dentro de una transacción. `PasanakuController` expone rutas GET y POST; la clase lleva `[Authorize]`.

La revisión confirma estas rutas en el código, pero no ejecutó llamadas ni validó la instancia SQL configurada. El login del repositorio compara la contraseña recibida con el campo `PasswordHash`; debe verificarse que el almacenamiento y validación utilicen hash de contraseñas de forma segura antes de un despliegue.

### Mejoras pendientes de base de datos

1. Probar conexión, registro, consulta, pagos y cierre de turno contra una base de prueba.
2. Revisar el almacenamiento y comprobación de contraseñas; no guardar contraseñas en texto plano.
3. Definir edición/desactivación de usuarios, grupos y miembros. Para pagos, preferir una reversión auditable antes que borrado directo.
4. Comprobar validación de pertenencia de usuario al grupo y comportamiento bajo pagos/avances simultáneos.
5. Alinear README, scripts y configuración con la estructura realmente entregada.

## MISIÓN 03 — Infrastructure Request

**Solicitud preliminar sujeta a revisión y autorización docente.** VM combinada para un MVP de aula; se puede separar API y base de datos si la capacidad del clúster lo permite.

| Recurso | Solicitud preliminar Pasanaku |
|---|---|
| vCPU | 4 |
| RAM | 8 GB |
| Almacenamiento | 80 GB SSD virtual |
| Sistema operativo | Ubuntu Server 24.04 LTS x64 |
| API | ASP.NET Core Runtime 10 |
| Frontend / proxy | Nginx para archivos estáticos, HTTPS y proxy inverso |
| Motor | SQL Server 2025 (17.x) Express; CU 1 o posterior para Ubuntu 24.04 |
| Base de datos | `PasanakuDB` |

1. **Componentes para instalar:** API ASP.NET Core, frontend estático, Nginx, SQL Server y base `PasanakuDB`. El repositorio incluye frontend web y backend; este último accede a SQL mediante ADO.NET.
2. **Sistema y software:** Ubuntu Server 24.04 LTS x64, .NET 10 ASP.NET Core Runtime, Nginx y SQL Server 2025 Express. .NET 10 está disponible para Ubuntu 24.04 LTS; SQL Server 2025 soporta Ubuntu 24.04 desde CU 1. [Compatibilidad de .NET y Ubuntu](https://learn.microsoft.com/en-us/dotnet/core/install/linux-ubuntu-decision), [SQL Server 2025 en Linux](https://learn.microsoft.com/en-us/sql/linux/sql-server-linux-whats-new-2025?view=sql-server-ver17). Para desplegar la aplicación compilada no se requiere el SDK en el servidor.
3. **Recursos:** 4 vCPU, 8 GB RAM y 80 GB de almacenamiento.
4. **Motor y versión:** los archivos indican SQL Server y `PasanakuDB`, pero no fijan versión. Se propone SQL Server 2025 Express por coherencia con el laboratorio NEXUS; validar el script durante la instalación.
5. **Conexión:** los usuarios entran con un navegador a una dirección HTTPS del aula. Nginx entrega la web y reenvía solicitudes API a ASP.NET Core. La API se conecta a SQL por interfaz local/red privada; no publicar el puerto SQL 1433 a usuarios. Cambiar la URL del frontend que hoy apunta a `https://localhost:7056/api` por la URL del servidor. Restringir SSH a administración.
6. **Justificación:** una VM aloja sistema operativo, proxy/web, API y base de datos, por eso necesita más memoria y CPU que NEXUS. 4 vCPU y 8 GB permiten atender sesiones de aula de baja concurrencia; 80 GB cubren sistema, paquetes, base, logs y respaldos iniciales.

### Configuración para el piloto

- Guardar la cadena de conexión y la clave JWT fuera de archivos versionados; cargarlas desde secretos o variables de entorno aprobadas por el docente.
- Usar HTTPS con certificado del entorno de laboratorio.
- Permitir al público del aula solo HTTPS (443); limitar SSH a administración y SQL 1433 a la conexión local/privada.
- Programar respaldos diarios y comprobar una restauración. Los snapshots de Proxmox no reemplazan respaldos de SQL.

# RESUMEN DE SOLICITUDES PARA EL DOCENTE

| Proyecto | Sistema/servicios | Recursos | Conectividad |
|---|---|---|---|
| NEXUS | Windows Server 2025; SQL Server 2025 Express; `NexusDB` | 2 vCPU / 4 GB RAM / 40 GB | La base puede alojarse; falta integrar el juego para que guarde y continúe partidas |
| Pasanaku Digital | Ubuntu 24.04; Nginx; .NET 10; SQL Server 2025 Express; `PasanakuDB` | 4 vCPU / 8 GB RAM / 80 GB | Navegador por HTTPS; API a SQL por interfaz local o red privada |

**Solicitud:** asignar estos recursos únicamente como entorno de laboratorio, sujeto a disponibilidad del clúster Proxmox y autorización del docente. Después del piloto, ajustar según consumo real.





