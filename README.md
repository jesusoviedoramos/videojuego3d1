# THE ADVENTURE OF THE BALL IN THE SKY

## Descripción del proyecto

THE ADVENTURE OF THE BALL IN THE SKY es un videojuego desarrollado en Unity 3D. El jugador controla una pelota que debe desplazarse por plataformas,
recolectando monedas hasta completar el nivel.

El objetivo principal es conseguir las 12 monedas sin caer del escenario.

## Eventos implementados

### 1. Recolección de monedas
Cuando el jugador entra en contacto con una moneda, esta desaparece del escenario, el contador aumenta y se reproduce un efecto de sonido.

**Objetivo:** entregar retroalimentación inmediata al jugador y permitirle conocer su progreso durante el nivel.

### 2. Caída del escenario
Cuando la pelota cae por debajo del límite establecido (Y = -15), el nivel se reinicia automáticamente. Las monedas vuelven a aparecer y
el jugador debe comenzar nuevamente.

**Objetivo:** evitar que el jugador quede fuera del escenario y permitirle volver a intentar completar el nivel.

### 3. Victoria
Cuando el jugador consigue las 12 monedas, se activa el menú de victoria y se detiene el movimiento de la pelota.

**Objetivo:** indicar que el objetivo principal del nivel fue completado.

### 4. Pausa del juego
El jugador puede detener temporalmente la partida mediante el botón de pausa o la tecla ESC. Desde este menú puede continuar, reiniciar o regresar al menú principal.

**Objetivo:** permitir que el jugador controle el ritmo de su partida.

## Efectos de sonido y música

### Sonido de recolección de monedas
Se seleccionó el archivo `Coin1.ogg` para reproducirse cada vez que el jugador recoge una moneda.

**Razón de la elección:** se busca entregar una respuesta auditiva clara e inmediata que acompañe la recolección del objeto y haga que la interacción resulte más satisfactoria.

### Música de fondo
Se incorporó una pista musical en formato OGG que se reproduce continuamente durante el juego.

**Razón de la elección:** proporcionar un ambiente sonoro agradable, evitar que el juego se sienta vacío y acompañar al jugador durante la partida.

La música continúa reproduciéndose al cambiar entre el menú principal y el nivel, evitando interrupciones o duplicaciones.

## Menús del juego

- **MainMenu:** permite iniciar el juego o salir de la aplicación.
- **PauseMenu:** permite continuar, reiniciar o regresar al menú principal.
- **Win Menu:** aparece al recolectar las 12 monedas y permite reiniciar o regresar al menú principal.

## Tecnologías utilizadas

- Unity 6.2
- C#
- TextMeshPro
- Audio Source
- Git y GitHub

## Objetivo del proyecto

Desarrollar un videojuego funcional aplicando conceptos de programación, físicas, detección de colisiones, eventos, interfaces de usuario y reproducción de audio.
