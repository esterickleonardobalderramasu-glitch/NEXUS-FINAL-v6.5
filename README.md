# 🛰️ NEXUS / DEAD SIGNAL: PROTOCOLO RIG (`NexusVideojuegoEngine`)

Motor y videojuego de acción táctica desarrollado en C# (.NET / Windows Forms) que integra simulación 3D en tercera persona, carga de mallas `.obj` con estética de la terminal **Aegis-7**, administración de cadete y ranuras de partida, audio ambiental persistente, guardado local en JSON (`saves_protocolo_rig.json` y `config_protocolo_rig.json`) y persistencia relacional en SQL Server (`DeadSignal_DB`).

> *"Cada apagón borra la memoria volátil de la estación. Sincroniza tu traje RIG para que el sistema nunca vuelva a olvidar."*

---

## 📖 Propósito y Alcance

* **Propósito:** Proveer una aplicación de escritorio en C# / Windows Forms con renderizado 3D, carga de mallas `.obj`, progresión del cadete, audio ambiental y doble capa de persistencia (JSON local y SQL Server).
* **Qué resuelve:**
  * Conserva el estado de partida y la configuración entre sesiones mediante archivos JSON locales y operaciones transaccionales en `DeadSignal_DB`.
  * Carga activos 3D (como `cyber_ninja.obj`) y efectos visuales dentro de una interfaz táctica **Aegis-7** sin depender de motores gráficos externos pesados.
  * Centraliza el acceso a partida, realidades, modo cooperativo y ajustes desde el menú principal.
* **Dirigido a:** Evaluadores de QA, desarrolladores y pruebas del prototipo.

---

## ✨ Funcionalidades Principales (`v1.0.0-rc.1`)

* **Simulación 3D y combate (`FormMapa2D.cs`):** Bucle con `deltaTime`, cámara en tercera persona, desplazamiento, dash, disparo de plasma, ataque con guadaña, granadas, radar, partículas y HUD en tiempo real.
* **Modelos y materiales 3D (`Models3D/`):** Carga de mallas `.obj` mediante `ModeloObj3D.cs` y `JugadorModel3D.cs`, con respaldo procedural y acabados como `BlindajeCarbono`, `MetalTitanio` y `EmisivoNeon`.
* **Menú Aegis-7 y partidas (`FormMenu.cs`):** Tabla de ranuras (`ID`, `RANURA`, `SECTOR / REALIDAD`, `NVL`, `VIDA`), resumen de la ranura seleccionada y acciones de cargar, guardar, crear nueva operación o eliminar ranura.
* **Modos, realidades y opciones:** Acceso a modo **Cooperativo**, **Realidad Alpha**, **Realidad Beta** y **Realidad Gamma**, además de ajustes de **Audio** y **Destello de cámara** con audio ambiental persistente (`AudioMenuOrbital` y `AudioTerrorAmbiental`).
* **Formularios y dominio:** Navegación entre `FormMenu.cs`, `FormRegistroCadete.cs`, `FormNarrativa.cs`, `FormBovedaMemoria.cs`, `FormReportesYDatasets.cs`, `FormSelectorEstacion.cs` y `FormMapa2D.cs`, junto con las clases `Personaje` y `Cadete`.

---

## 🏗️ Arquitectura del Proyecto

| Componente | Responsabilidad | Tecnología |
| :--- | :--- | :--- |
| `Personaje` y `Cadete` | Entidades del juego, progreso (`XP`, `Rango`) e inventario. | POO en C# (clases, herencia y encapsulamiento). |
| `Models3D/` | Carga, transformación, sombreado y respaldo de mallas `.obj` / `.mtl`. | `System.Numerics` y geometría 3D. |
| `FormMapa2D.cs` | Bucle con `deltaTime`, cámara, combate, renderizado y HUD. | Windows Forms y GDI+. |
| Formularios de flujo (`FormMenu`, `FormRegistroCadete`, `FormNarrativa`, `FormBovedaMemoria`, `FormReportesYDatasets`, `FormSelectorEstacion`) | Menú **Aegis-7**, gestión de ranuras, realidades, opciones, narrativa y reportes. | Windows Forms, `Timer`, `DataGridView` y controles UI. |
| `ModelosPersistencia.cs` y `GestorBD.cs` | DTOs (`PartidaCompletaDTO`, `EstadoCadeteDTO`, `EntidadMapaDTO`), JSON local y SQL Server. | `System.Text.Json`, `Microsoft.Data.SqlClient`, `DataSet` y transacciones. |

---

## 💾 Persistencia Local y Base de Datos

* **JSON local:**
  * `saves_protocolo_rig.json`: Guarda ranuras y datos de partida (`PartidaCompletaDTO`, `EstadoCadeteDTO`, `Entidades`).
  * `config_protocolo_rig.json`: Guarda opciones del sistema (audio, efectos visuales y preferencias).
* **SQL Server (`DeadSignal_DB`):** Gestionado en `GestorBD.cs` con `Microsoft.Data.SqlClient`, consultas parametrizadas, `DataSet` y transacciones (`BeginTransaction`, `Commit`, `Rollback`) sobre las tablas `Jugadores`, `Partidas`, `EstadoCadete`, `EntidadesMapa` y `BitacoraEventos`.

---

## 🎮 Controles

* **W A S D / Flechas:** Mover y orientar.
* **Clic Izquierdo / Espacio:** Disparar arma de plasma.
* **Q / Clic Derecho:** Ataque con guadaña.
* **3 / G:** Lanzar granada.
* **F / Shift:** Dash con propulsores.
* **R:** Recargar.
* **F2:** Abrir selector de estación (`FormSelectorEstacion`).
* **P / ESC:** Pausar, liberar cursor o volver al menú según la pantalla.

---

## ⚙️ Instalación, Compilación y Ejecución

1. **Requisitos:** Windows, Visual Studio (con carga de escritorio `.NET`) y SQL Server si deseas probar la persistencia en `DeadSignal_DB`.
2. **Abrir solución:** Abre el archivo `.sln` del proyecto en Visual Studio.
3. **Configurar persistencia:**
   * Para uso local con JSON, la aplicación genera o lee `saves_protocolo_rig.json` y `config_protocolo_rig.json` en la carpeta de ejecución.
   * Para SQL Server, crea la base `DeadSignal_DB` con las tablas del proyecto y revisa la cadena de conexión en `GestorBD.cs` (sin incluir credenciales reales en el repositorio).
4. **Activos 3D:** Comprueba que los archivos de `Models3D/` (como `cyber_ninja.obj`) existan y se copien al directorio de salida al compilar.
5. **Ejecutar:** Compila la solución (`Ctrl + Shift + B`) y ejecuta con `F5` (o mediante `dotnet build` / `dotnet run` según corresponda).

---

## 🧪 Guía Rápida para QA (`v1.0.0-rc.1`)

1. Abre la aplicación y verifica que `FormMenu.cs` cargue sin errores y reproduzca el audio correspondiente.
2. Registra o selecciona jugador/cadete, crea una partida y entra a `FormMapa2D.cs`.
3. Avanza estado/entidades, guarda la partida, cierra la aplicación por completo, vuelve a abrirla y carga la ranura para comprobar que los datos se mantengan.
4. Revisa el borrado de ranuras, el cambio entre realidades (**Alpha**, **Beta**, **Gamma**), el modo **Cooperativo** y las **Opciones**.

---

## ⚠️ Limitaciones Conocidas (`v1.0.0-rc.1`)

* **Sincronización entre JSON y SQL Server:** Revisa y valida manualmente que los cambios guardados en local y en `DeadSignal_DB` queden consistentes en cada flujo.
* **Integridad y consultas pendientes en BD:** Verifica el comportamiento al eliminar partidas con registros relacionados y revisa si falta algún flujo de consulta/actualización puntual en la base de datos.
* **Rendimiento gráfico:** En equipos sin GPU dedicada o máquinas virtuales sin aceleración 3D, el rendimiento visual puede ser menor.
