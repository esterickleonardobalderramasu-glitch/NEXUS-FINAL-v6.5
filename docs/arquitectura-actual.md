# Arquitectura Actual — NexusVideojuegoEngine (v6.5)

## Visión general
El proyecto **NEXUS-FINAL-v6.5** combina una aplicación de escritorio en Windows Forms / C# (`NexusVideojuegoEngine`), el renderizado 3D con modelos `.obj` (`Models3D/`), y la persistencia relacional en SQL Server (`DeadSignal_DB` / `NexusV65DB.sql`).

## Componentes principales
- **Interfaz y bucle principal (`FormMapa2D.cs` y formularios):** gestiona la navegación, el bucle de actualización con `deltaTime`, la cámara, el combate y el HUD.
- **Pipeline de modelos 3D (`Models3D/`):** carga y proyecta mallas `.obj` (como `cyber_ninja.obj`) junto con estructuras, enemigos y arsenal.
- **Dominio y persistencia (`Personaje.cs`, `Cadete.cs`, `GestorBD.cs`):** representa el estado del jugador/partida y ejecuta las operaciones contra SQL Server.
- **Base de datos:** almacena jugadores, partidas, estado del cadete, entidades del mapa y bitácora de eventos.

## Estado actual y evolución
Este documento describe la base actual del sistema y se complementa con `arquitectura-propuesta.md`, `analisis-tecnico.md` y `modelo-de-datos-propuesto.md`.
