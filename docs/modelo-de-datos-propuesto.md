# Modelo de Datos Propuesto — Dead Signal / NexusVideojuegoEngine

## Objetivo
Definir una estructura de datos relacional y en memoria clara, normalizada y desacoplada para persistir el estado de jugadores, partidas, cadetes, entidades del mapa y eventos en SQL Server (`DeadSignal_DB` / `NexusV65DB`).

## Entidades principales propuestas
- **Jugadores:** identifica al operador/usuario, su código de cadete y su fecha de registro.
- **Partidas:** agrupa las ranuras guardadas por jugador, el sector o estación actual y el avance/turnos jugados.
- **EstadoCadete:** almacena vida actual y máxima, experiencia (XP), nivel, posición en el mundo y recursos/cargas EMP asociados a una partida.
- **EntidadesMapa:** registra los elementos o enemigos activos/persistidos en el sector, su tipo, posición y estado.
- **BitacoraEventos:** audita acciones relevantes, hitos o sucesos ocurridos durante la partida.

## Buenas prácticas de persistencia
- Utilizar consultas parametrizadas y transacciones (`BeginTransaction` / `Commit` / `Rollback`) desde `GestorBD.cs`.
- Mantener la integridad referencial mediante llaves primarias y foráneas (`PK` / `FK`).
- Evitar cadenas de conexión con credenciales reales en el código o en la documentación.
