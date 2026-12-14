# 🛰️ NEXUS / DEAD SIGNAL: PROTOCOLO RIG (`NexusVideojuegoEngine`)

Motor y videojuego de acción táctica desarrollado en **C# (.NET / Windows Forms)** que combina simulación 3D en tercera persona, pipeline de modelos `.obj` (con estética negro obsidiana y rojo neón), gestión de cadete/partidas y persistencia relacional en **SQL Server**.

> *"Cada apagón borra la memoria volátil de la estación. Sincroniza tu traje RIG contra la Bóveda Relacional para que el sistema nunca vuelva a olvidar."*

---

## 📖 Propósito, Problema que Resuelve y Usuarios Objetivo
- **Propósito:** Proveer una solución de simulación y combate en **C# / Windows Forms** con renderizado 3D por software, carga de mallas `.obj`, progresión del cadete y persistencia estructurada en base de datos, manteniendo una arquitectura mantenible y documentada en GitHub.
- **Problema que resuelve:**
  - Evita la pérdida de progreso y estado entre sesiones mediante persistencia relacional transaccional en SQL Server.
  - Integra mallas 3D optimizadas (como `cyber_ninja.obj`) y efectos visuales consistentes sin depender de motores gráficos externos pesados.
  - Facilita que cualquier desarrollador o evaluador comprenda, compile y continúe el proyecto gracias a la estandarización del repositorio.
- **Usuarios objetivo:** Jugadores de pruebas del prototipo, integrantes del equipo de desarrollo y docentes/evaluadores que revisan el código, la arquitectura y la gestión del repositorio.

---

## 👥 Integrantes y Responsabilidades
- **[Nombre Apellido 1]:** [Ej. Motor 3D en `FormMapa2D.cs`, cámara en tercera persona, movimiento/rotación y combate]
- **[Nombre Apellido 2]:** [Ej. Pipeline de modelos 3D (`Models3D/`, `JugadorModel3D.cs`, `ModeloObj3D.cs`, optimización en Blender)]
- **[Nombre Apellido 3]:** [Ej. Dominio y persistencia (`Cadete.cs`, `GestorBD.cs`, `ModelosPersistencia.cs`) y formularios de menú/bóveda/reportes]
- **[Nombre Apellido 4]:** [Ej. Documentación técnica, diagramas, planificación y estandarización del repositorio GitHub]

> Detalle completo en [Integrantes y roles](docs/equipo/integrantes-y-roles.md) y [Acuerdos de trabajo](docs/equipo/acuerdos-de-trabajo.md).

---

## ✨ Funcionalidades Principales y Estado del Proyecto
- **Motor 3D en Tercera Persona (`FormMapa2D.cs`):** Cubierta con rejilla y líneas guía neón, sombras de contacto, ondas de choque, partículas, radar y HUD táctico en tiempo real con `deltaTime`.
- **Pipeline de Activos 3D (`Models3D/`):** Carga de mallas `.obj` (como `cyber_ninja.obj` con flujo TRELLIS + Blender) mediante `ModeloObj3D.cs` y `JugadorModel3D.cs`, con respaldo procedural y acabado de materiales (`BlindajeCarbono`, `MetalTitanio`, `EmisivoNeon`).
- **Combate y Habilidades:** Desplazamiento (`WASD`), dash con propulsores (`F` / `Shift`), disparo de plasma (clic izquierdo / `Espacio`), corte con guadaña (`Q` / clic derecho), lanzamiento de granadas (`3` / `G`) y oleadas de enemigos infestados.
- **Flujo de Aplicación, Cadete y Bóveda:** Navegación entre `FormMenu.cs`, `FormRegistroCadete.cs`, `FormNarrativa.cs`, `FormBovedaMemoria.cs`, `FormReportesYDatasets.cs`, `FormSelectorEstacion.cs` y `FormMapa2D.cs`, con clases `Personaje` y `Cadete` (`XP`, `Rango`, `Inventario`).
- **Persistencia Relacional (`GestorBD.cs`):** Acceso a datos con `Microsoft.Data.SqlClient`, consultas parametrizadas, `DataSet` y transacciones (`BeginTransaction`, `Commit`, `Rollback`) sobre `DeadSignal_DB`.
- **Estado actual (v7.2 / v6.5 3D):** En desarrollo activo — núcleo jugable funcional, modelo `.obj` del Cyber-Ninja integrado y ajuste fino de suavizado de movimiento/rotación y limpieza de capas heredadas en curso.

---

## 🏗️ Arquitectura del Proyecto y POO

| Capa / Componente | Responsabilidad Técnica | Conceptos / Tecnologías |
| :--- | :--- | :--- |
| **`Personaje` / `Cadete`** | Entidades base y perfil del cadete (`XP`, `Rango`, `Inventario`). | **POO:** Clases, herencia (`:`), encapsulamiento y polimorfismo. |
| **`Models3D/` (`ModeloObj3D`, `JugadorModel3D`, etc.)** | Carga, transformación, sombreado y respaldo de mallas 3D (`.obj` / `.mtl`). | `System.Numerics`, geometría triangular y materiales. |
| **`FormMapa2D.cs`** | Bucle principal con `deltaTime`, cámara 3ra persona, combate, renderizado y HUD. | Windows Forms, GDI+, captura de teclado/ratón y física/colisiones. |
| **`FormMenu`, `FormRegistroCadete`, `FormNarrativa`, `FormBovedaMemoria`, `FormReportesYDatasets`, `FormSelectorEstacion`** | Interfaz de usuario, autenticación/perfil, narrativa/bitácora, gestión de ranuras, reportes y temas/estructuras. | Windows Forms, `Timer`, `RichTextBox`, `DataGridView` y `MessageBox`. |
| **`ModelosPersistencia.cs` / `GestorBD.cs`** | DTOs de estado y acceso a datos relacionales en SQL Server. | ADO.NET, `Microsoft.Data.SqlClient`, `DataSet` y transacciones ACID. |

---

## 🗄️ Base de Datos (`DeadSignal_DB`)
La persistencia relacional contempla tablas normalizadas y operaciones CRUD protegidas por transacciones:
- **`Jugadores`:** Perfiles de operadores (`IdJugador`, `NombreUsuario`, `CodigoCadete`, `FechaRegistro`).
- **`Partidas`:** Ranuras guardadas por jugador (`IdPartida`, `IdJugador`, `NombreRanura`, `SectorActual`, `TurnosJugados`).
- **`EstadoCadete`:** Estado vital, progresión (`ExperienciaXP`, `Nivel`), posición y recursos (`CargasEMP`).
- **`EntidadesMapa`:** Estado/entidades de la partida y estación.
- **`BitacoraEventos`:** Registro de eventos y sincronizaciones consultable desde la aplicación.

> Revisa detalles, scripts y diagramas en [Modelo de datos](docs/modelo-de-datos.md) y en la carpeta `database/`.

---

## 🎮 Controles Principales
- **`W` `A` `S` `D` / Flechas:** Desplazamiento y orientación.
- **`Clic Izquierdo` / `Espacio`:** Disparar arma de plasma.
- **`Q` / `Clic Derecho`:** Ataque con guadaña.
- **`3` / `G`:** Lanzar granada.
- **`F` / `Shift`:** Activar dash con propulsores.
- **`R`:** Recargar munición.
- **`F2`:** Abrir selector de estación/estructuras (`FormSelectorEstacion`).
- **`P` / `ESC`:** Pausar / liberar cursor o volver al menú según la vista.

---

## ⚙️ Instalación, Configuración y Ejecución
1. **Requisitos:** Visual Studio (con carga de trabajo de escritorio .NET) y SQL Server (LocalDB / SQLEXPRESS / Developer) si utilizas persistencia en BD.
2. **Clonar y abrir:** Clona el repositorio y abre la solución (`.sln`) en **Visual Studio**.
3. **Base de datos:** Ejecuta el script correspondiente en `database/` dentro de **SSMS** para crear `DeadSignal_DB` y sus tablas, y ajusta la cadena de conexión en `GestorBD.cs` si usas otra instancia (sin subir credenciales reales al repositorio).
4. **Activos 3D:** Verifica que los archivos de `Models3D/` (como `cyber_ninja.obj`) estén presentes y configurados para copiarse a la salida al compilar.
5. **Ejecutar:** Compila y presiona **`F5`** en Visual Studio.

---

## 📚 Documentación, Diagramas y Planificación
- [Visión y alcance](docs/vision-y-alcance.md)
- [Requisitos](docs/requisitos.md)
- [Arquitectura](docs/arquitectura.md)
- [Modelo de datos](docs/modelo-de-datos.md)
- [Planificación](docs/planificacion/planificacion.md) · [Diagrama de Gantt](docs/planificacion/gantt/) · [Seguimiento](docs/planificacion/seguimiento.md)
- [Diagramas](docs/diagramas/) · [Manuales](docs/manuales/)
- [Integrantes y roles](docs/equipo/integrantes-y-roles.md) · [Acuerdos de trabajo](docs/equipo/acuerdos-de-trabajo.md)
- [Contribuir](CONTRIBUTING.md) · [Historial de cambios](CHANGELOG.md) · [Seguridad](SECURITY.md) · [Licencia](LICENSE)
