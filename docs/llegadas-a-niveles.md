# Llegadas caminando a cada etapa

El personaje conserva su posición al inicializar un cruce o una transición y camina hasta el punto de entrada. La aproximación usa la velocidad de caminata automática de `PlayerStats.TransitionForwardSpeed` (2,2 unidades por segundo en la configuración actual).

`GridMovement` selecciona la casilla inicial, mantiene `IsMoving` e `IsEnteringGrid` durante la aproximación y la alcanza desde `FixedUpdate`. `LevelFlowManager` espera esa llegada antes de iniciar la cuenta regresiva. La llegada inicial del juego también pasa por ese movimiento; el acceso de prueba del editor conserva su colocación directa en el nivel seleccionado.

`TransitionMovement` activa la animación habitual y camina hasta la entrada del carril con `IsEnteringRoute`. Después continúa por la ruta sin desactivar el movimiento. Mientras se aproxima, la cámara sigue su posición real, manteniendo la dirección de la ruta. Los controles de desplazamiento y salto se habilitan al terminar la aproximación.

`TransitionPathFollower` consume la distancia disponible en cada paso de física al cruzar los puntos intermedios, en lugar de acercarse y completar el tramo con un salto. La dirección se obtiene del segmento para que la cercanía al siguiente punto no cambie momentáneamente la orientación del carril. Se eliminó del prefab el antiguo ajuste de distancia que provocaba ese salto.

Se verificó en una copia de Unity con los mismos scripts y prefab:

- 32 llegadas a cruces: las cuatro casillas de los ocho niveles.
- 28 entradas de transición: las cuatro posiciones de salida de los siete cruces con tramo siguiente.
- Conservación de la posición al configurar, avance hacia el destino limitado por la velocidad y animación de caminar/correr activa durante la aproximación.
- Pausa y reanudación en ambos tipos de llegada, conservando la posición y el destino; bloqueo de órdenes de movimiento y salto durante la aproximación.
- Una ruta completa sin superar la distancia de avance permitida al pasar por sus puntos intermedios y su extremo.
- Partida completa con los ocho cruces y las siete transiciones, comprobando llegada antes de la cuenta regresiva y de habilitar controles. El daño se desactivó solo en la copia de prueba para recorrer toda la secuencia.
