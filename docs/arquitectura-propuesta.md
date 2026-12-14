# Arquitectura Propuesta — NexusVideojuegoEngine

## Objetivo de evolución
Proponer mejoras estructurales para desacoplar aún más la interfaz de usuario, el bucle y renderizado 3D, la carga de modelos `.obj` y el acceso a datos en SQL Server, manteniendo la estabilidad del rendimiento y la claridad del código.

## Capas propuestas
- **Presentación (Windows Forms / GDI+):** formularios de menú, registro de cadete, narrativa, bóveda de memoria, reportes y ventana principal de juego enfocada en entradas, HUD y presentación.
- **Simulación y renderizado 3D (`FormMapa2D.cs` y `Models3D/`):** actualización desacoplada por `deltaTime`, gestión clara de mallas `.obj` (`cyber_ninja.obj`, enemigos, arsenal y estructuras) evitando duplicación de entidades o armas.
- **Dominio (`Personaje.cs`, `Cadete.cs`, DTOs):** reglas del cadete, progresión, inventario, combate y estructuras de datos para transferencia de estado.
- **Persistencia (`GestorBD.cs` y base de datos):** operaciones parametrizadas y transaccionales hacia SQL Server con manejo controlado de errores y configuración segura.

## Beneficios esperados
- Mayor facilidad para depurar fallos visuales, de colisiones o de guardado.
- Menor acoplamiento entre los formularios y las consultas SQL.
- Base más ordenada para futuras versiones, pruebas y documentación del proyecto.
