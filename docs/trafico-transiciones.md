# Tráfico en las transiciones

Cada transición usa un asset propio y lo ejecuta una sola vez. Se combinan distintos órdenes de carriles, tipos de vehículo, pausas y oleadas dobles; las secuencias no son copias de un mismo patrón.

| Transición | Asset | Pasos | Autos | Emisión |
| --- | --- | ---: | ---: | ---: |
| 1→2 | `Transition1To2TrafficPattern` | 24 | 27 | 24,2 s |
| 2→3 | `Transition2To3TrafficPattern` | 25 | 29 | 24,7 s |
| 3→4 | `Transition3To4TrafficPattern` | 26 | 30 | 25,45 s |
| 4→5 | `Transition4To5TrafficPattern` | 27 | 32 | 26,75 s |
| 5→6 | `Transition5To6TrafficPattern` | 28 | 33 | 27,2 s |
| 6→7 | `Transition6To7TrafficPattern` | 29 | 35 | 27,55 s |
| 7→8 | `Transition7To8TrafficPattern` | 30 | 36 | 28 s |

El tráfico empieza antes de que el cruce anterior termine de emitir autos. `TrafficPatternController` comprueba `RemainingSpawnTime` en cada paso de física y emite `SpawningFinishing` al alcanzar los segundos configurados en `LevelFlowSettings.TransitionTrafficLeadTime` (2 s). `LevelFlowManager` activa entonces el tráfico y las zonas de salida de la transición siguiente. El aviso ocurre también dentro de una pausa larga del último paso, sin tener que esperar al próximo cambio de progreso. Esto suma un adelanto al tiempo que ya tardan los últimos vehículos y obstáculos del cruce en despejar la calle. Los puntos de aparición conservan su posición fuera de cámara.

Cuando comienza la caminata se continúa la secuencia en marcha, sin reiniciarla, y el progreso del HUD conserva sus pasos. Las emisiones más largas sostienen el tráfico al final de la ruta; al llegar al extremo se detiene la secuencia y se retiran sus vehículos mediante el mecanismo habitual. Al perder se detienen tanto el patrón actual como el que haya empezado por adelantado.

Los intervalos de todos los patrones usan plazos acumulados de `Time.fixedTimeAsDouble` y esperan pasos de física. Así comparten reloj con los vehículos y no acumulan un cuadro de retraso por cada paso corto. La pausa congela ese reloj.
