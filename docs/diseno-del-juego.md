# Diseño del Juego — Dead Signal: Protocolo RIG

## Concepto y ambientación
Videojuego de acción y exploración en entorno sci-fi (`NexusVideojuegoEngine`), donde el jugador controla a un cadete en sectores o estaciones modulares, enfrentando amenazas y gestionando su estado, progresión y memoria de partida.

## Jugabilidad y controles principales
- **Movimiento y desplazamiento:** navegación en el mapa con `WASD` y evasión/impulso (`F` o `Shift`), con interpolación suavizada por `deltaTime`.
- **Cámara y exploración:** vista en tercera persona con cámara suavizada y selector de estaciones/estructuras modulares.
- **Combate y habilidades:** disparo de plasma (clic o `Espacio`), ataque con guadaña (`Q`), granadas (`3` o `G`), recarga (`R`) y gestión de cargas EMP o vida del cadete.
- **Oleadas y entidades:** enfrentamiento contra enemigos en el sector, estructuras del entorno y lectura del radar/HUD táctico.

## Flujo de pantallas y progresión
El jugador navega desde el menú principal hacia el registro de cadete, narrativa, bóveda de memoria (crear, cargar o purgar ranuras persistidas en base de datos), reportes y el mapa principal de juego.
