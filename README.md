# 🛰️ NEXUS / DEAD SIGNAL: PROTOCOLO RIG (`NexusVideojuegoEngine`)

Motor y videojuego de acción táctica desarrollado en C# (.NET / Windows Forms) que combina simulación 3D en tercera persona, carga de mallas `.obj` (con estética oscura y acentos tácticos de la terminal **Aegis-7**), gestión de cadete y ranuras de partida, audio ambiental persistente, guardado local en JSON (`saves_protocolo_rig.json` y `config_protocolo_rig.json`) y persistencia relacional en SQL Server (`DeadSignal_DB`).

> *"Cada apagón borra la memoria volátil de la estación. Sincroniza tu traje RIG para que el sistema nunca vuelva a olvidar."*

---

## 📖 Propósito, Problema que Resuelve y Usuarios Objetivo

* **Propósito:** Proveer una solución de simulación y combate en C# / Windows Forms con renderizado 3D por software, carga de mallas `.obj`, progresión del cadete, audio ambiental y persistencia estructurada, manteniendo una arquitectura clara y mantenible.
* **Problema que resuelve:**
  * Evita la pérdida de progreso y configuración entre sesiones mediante guardado local en JSON (`saves_protocolo_rig.json` y `config_protocolo_rig.json`) y persistencia relacional transaccional en SQL Server (`DeadSignal_DB`).
  * Integra mallas 3D optimizadas (como `cyber_ninja.obj`) y efectos visuales consistentes sin depender de motores gráficos externos pesados.
  * Ofrece una interfaz **Aegis-7** escalada y un flujo directo desde el menú principal para administrar partidas, realidades, modo cooperativo y opciones.
  * Facilita que cualquier integrante o evaluador comprenda, compile y dé continuidad al proyecto.
* **Usuarios objetivo:** Jugadores de prueba del prototipo, integrantes del equipo de desarrollo y docentes o evaluadores que revisan el código y la arquitectura.

---

## 👥 Integrantes y Responsabilidades

* **[Nombre Apellido 1]:** Motor 3D en `FormMapa2D.cs`, cámara en tercera persona, movimiento/rotación y combate.
* **[Nombre Apellido 2]:** Pipeline de modelos 3D (`Models3D/`, `JugadorModel3D.cs`, `ModeloObj3D.cs`, optimización en Blender).
* **[Nombre Apellido 3]:** Dominio y persistencia (`Cadete.cs`, `GestorBD.cs`, `ModelosPersistencia.cs`, guardado local JSON) y formularios de menú, bóveda y reportes.
* **[Nombre Apellido 4]:** Documentación técnica, diagramas, planificación y estandarización del proyecto.

Detalle completo en *Integrantes y roles* y *Acuerdos de trabajo*.

---

## ✨ Funcionalidades Principales y Estado del Proyecto

* **Motor 3D en Tercera Persona (`FormMapa2D.cs`):** Cubierta con rejilla y líneas guía, sombras de contacto, ondas de choque, partículas, radar y HUD táctico en tiempo real con `deltaTime`.
* **Pipeline de Activos 3D (`Models3D/`):** Carga de mallas `.obj` (como `cyber_ninja.obj`) mediante `ModeloObj3D.cs` y `JugadorModel3D.cs`, con respaldo procedural y acabado de materiales (`BlindajeCarbono`, `MetalTitanio`, `EmisivoNeon`).
* **Menú Orbital y Gestión de Partidas (`FormMenu.cs`):**
  * Terminal **Aegis-7** escalada y centrada con tabla de ranuras (`ID`, `RANURA`, `SECTOR / REALIDAD`, `NVL`, `VIDA`) y resumen de estado de la ranura seleccionada.
  * Flujo de partidas con **Cargar partida (`[LOAD]`)**, **Guardar partida (`[SAVE]`)**, **Nueva operación (`[NEW]`)** y **Eliminar ranura (`[DEL]`)**.
  * Modos y ajustes integrados: **Cooperativo (`[CO-OP]`)**, **Explorar Realidades** (**Realidad Alpha**, **Realidad Beta** y **Realidad Gamma**) y **Opciones (`[CFG]`)** (audio orbital y destello de cámara).
* **Audio Ambiental Persistente:** Reproducción y transición controlada mediante `AudioMenuOrbital` y `AudioTerrorAmbiental`, conservando el estado al alternar paneles o regresar desde el mapa.
* **Combate y Habilidades:** Desplazamiento (`WASD`), dash con propulsores (`F` / `Shift`), disparo de plasma (clic izquierdo / `Espacio`), corte con guadaña (`Q` / clic derecho), lanzamiento de granadas (`3` / `G`) y oleadas de enemigos infestados.
* **Flujo de Aplicación, Cadete y Bóveda:** Navegación entre `FormMenu.cs`, `FormRegistroCadete.cs`, `FormNarrativa.cs`, `FormBovedaMemoria.cs`, `FormReportesYDatasets.cs`, `FormSelectorEstacion.cs` y `FormMapa2D.cs`, con clases `Personaje` y `Cadete` (`XP`, `Rango`, `Inventario`).
* **Persistencia Local y Relacional:** Almacenamiento local en JSON (`saves_protocolo_rig.json` y `config_protocolo_rig.json`) mediante `PartidaCompletaDTO`, `EstadoCadeteDTO` y `EntidadMapaDTO`, junto a la capa relacional en `GestorBD.cs` con `Microsoft.Data.SqlClient`, consultas parametrizadas, `DataSet` y transacciones (`BeginTransaction`, `Commit`, `Rollback`) sobre `DeadSignal_DB`.
* **Estado actual:** En desarrollo activo — núcleo jugable funcional, persistencia local JSON operativa, menú **Aegis-7** ampliado con carga/guardado, modo cooperativo, realidades **Alpha**, **Beta** y **Gamma**, opciones y audio del menú integrado.

---

## 🏗️ Arquitectura del Proyecto y POO

| Capa / Componente | Responsabilidad Técnica | Conceptos / Tecnologías |
| :--- | :--- | :--- |
| `Personaje` / `Cadete` | Entidades base y perfil del cadete (`XP`, `Rango`, `Inventario`). | POO: Clases, herencia (`:`), encapsulamiento y polimorfismo. |
| `Models3D/` (`ModeloObj3D`, `JugadorModel3D`, etc.) | Carga, transformación, sombreado y respaldo de mallas 3D (`.obj` / `.mtl`). | `System.Numerics`, geometría triangular y materiales. |
| `FormMapa2D.cs` | Bucle principal con `deltaTime`, cámara 3ra persona, combate, renderizado y HUD. | Windows Forms, GDI+, captura de teclado/ratón y física/colisiones. |
| `FormMenu`, `FormRegistroCadete`, `FormNarrativa`, `FormBovedaMemoria`, `FormReportesYDatasets`, `FormSelectorEstacion` | Menú **Aegis-7**, carga/guardado de partidas, modo **Cooperativo**, **Realidades (Alpha/Beta/Gamma)**, **Opciones**, narrativa/bitácora y reportes. | Windows Forms, `Timer`, `SynchronizationContext`, `RichTextBox`, `DataGridView` y `MessageBox`. |
| `ModelosPersistencia.cs` / JSON / `GestorBD.cs` | DTOs (`PartidaCompletaDTO`, `EstadoCadeteDTO`, `EntidadMapaDTO`), persistencia local en JSON (`saves_protocolo_rig.json`, `config_protocolo_rig.json`) y acceso a datos en SQL Server. | `System.Text.Json`, ADO.NET, `Microsoft.Data.SqlClient`, `DataSet` y transacciones ACID. |

---

## 💾 Persistencia Local y Base de Datos (`DeadSignal_DB`)

* **Persistencia local (JSON):** Guarda perfiles de operador, ranuras de partida (`PartidaCompletaDTO`, `EstadoCadeteDTO`, `Entidades`) en `saves_protocolo_rig.json` y ajustes del sistema en `config_protocolo_rig.json` junto al ejecutable.
* **Base de datos relacional (`DeadSignal_DB`):** Contempla tablas normalizadas y operaciones CRUD protegidas por transacciones:
  * **Jugadores:** Perfiles de operadores (`IdJugador`, `NombreUsuario`, `CodigoCadete`, `FechaRegistro`).
  * **Partidas:** Ranuras guardadas por jugador (`IdPartida`, `IdJugador`, `NombreRanura`, `SectorActual`, `TurnosJugados`).
  * **EstadoCadete:** Estado vital, progresión (`ExperienciaXP`, `Nivel`), posición y recursos (`CargasEMP`).
  * **EntidadesMapa:** Estado/entidades de la partida y estación.
  * **BitacoraEventos:** Registro de eventos y sincronizaciones consultable desde la aplicación.

Revisa detalles, scripts y diagramas en *Modelo de datos* y en la carpeta `database/`.

---

## 🎮 Controles Principales

* **W A S D / Flechas:** Desplazamiento y orientación.
* **Clic Izquierdo / Espacio:** Disparar arma de plasma.
* **Q / Clic Derecho:** Ataque con guadaña.
* **3 / G:** Lanzar granada.
* **F / Shift:** Activar dash con propulsores.
* **R:** Recargar munición.
* **F2:** Abrir selector de estación/estructuras (`FormSelectorEstacion`).
* **P / ESC:** Pausar / liberar cursor o volver al menú según la vista.

---

## ⚙️ Instalación, Configuración y Ejecución

1. **Requisitos:** Visual Studio (con carga de trabajo de escritorio `.NET`) y SQL Server (`LocalDB` / `SQLEXPRESS` / `Developer`) si utilizas persistencia en BD.
2. **Abrir solución:** Abre la solución (`.sln`) en Visual Studio.
3. **Persistencia local o BD:** El menú opera con guardado local automático en JSON (`saves_protocolo_rig.json` y `config_protocolo_rig.json`). Si utilizas SQL Server, ejecuta el script correspondiente en `database/` dentro de SSMS para crear `DeadSignal_DB` y ajusta la cadena de conexión en `GestorBD.cs` (sin almacenar credenciales reales en el código).
4. **Activos 3D:** Verifica que los archivos de `Models3D/` (como `cyber_ninja.obj`) estén presentes y configurados para copiarse a la salida al compilar.
5. **Ejecutar:** Compila (`Ctrl + Shift + B`) y presiona `F5` en Visual Studio.

---

## 📚 Documentación, Diagramas y Planificación

* Visión y alcance
* Requisitos
* Arquitectura
* Modelo de datos
* Planificación · Diagrama de Gantt · Seguimiento
* Diagramas · Manuales
* Integrantes y roles · Acuerdos de trabajo
* Contribuir · Historial de cambios · Seguridad · Licencia
