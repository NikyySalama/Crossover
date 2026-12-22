# Nivel 4: lluvia intensa

El recorrido continúa desde el tercer cruce por `TransitionLevel3_4` hasta `Level4`, ubicado en x=108. Al terminar el tráfico continúa hacia el nivel 5. La transición forma parte del progreso del nivel 3, como en los recorridos anteriores; la victoria definitiva ocurre al completar el nivel 8.

La lluvia empieza suavemente durante la transición. En el cruce alterna 6 segundos de lluvia moderada, 2 de aumento, 4 de chaparrón y 2 de descenso. Los parámetros se ajustan en `Level4RainWeather`, mediante `RainWeatherController`.

Durante los chaparrones, una bruma continua cubre calles y casas. Su densidad aumenta gradualmente desde una capa muy tenue en el centro hasta los laterales del escenario, a unas 11 unidades. Dos escalas de ruido animado deforman suavemente la distribución para evitar bordes rectos o círculos perfectos. En los intervalos de lluvia moderada la bruma se disipa; la niebla distante solo aporta ambiente.

Diecisiete charcos pequeños forman grupos asimétricos sobre el asfalto, con distintas posiciones, tamaños, proporciones y orientaciones. Cada posición modifica también el contorno del agua. Sus ondas pequeñas se calculan en unidades del mundo para evitar aros estirados. Las salpicaduras de los autos siguen la ubicación real de los charcos. Los charcos no causan daño ni modifican el movimiento.

El agua usa una reflexión planar compartida entre los charcos, mediante `PuddlePlanarReflection`. Una cámara reflejada sobre el plano del agua captura el escenario a 15 actualizaciones por segundo, a media resolución y con un ancho máximo de 768 píxeles. Excluye los propios charcos, la lluvia, la bruma y la interfaz para evitar reflejos recursivos y rayas de partículas. El renderizado restaura el sentido de culling al terminar y libera su textura al desactivarse. No modifica la configuración global de calidad.

El shader combina ese reflejo con una muestra del asfalto de la textura opaca de la cámara, distorsionada por ondas pequeñas. Los contornos tienen un borde húmedo fino y discontinuo; las gotas generan arcos pequeños y las luces reales del escenario generan brillos especulares. `Reflection strength` controla la mezcla del reflejo (0,32), `Rain ripple highlights` las gotas y el alfa de `Water tint` el recubrimiento (0,9). El color final ya incluye el asfalto refractado, por lo que ese alfa no equivale a una mancha opaca. Se eliminaron el color plano de cielo y el brillo uniforme artificial de la versión anterior.

`Level4RainTrafficPattern.asset` conserva la secuencia del patrón completo del nivel 3, con intervalos un 16 % más largos. Los niveles 1 a 3 también usan sus patrones completos.

El sonido de lluvia se mezcla por SFX. La pausa detiene el avance del clima y silencia el ambiente; al ganar o perder, la lluvia se desvanece. Al desactivar el controlador se restauran los valores de niebla previos. Los niveles 1 a 3 no activan los efectos.

Para probarlo en el editor, iniciar desde `Assets/Scenes/Menu.unity` y jugar hasta el cuarto cruce. El menú crea los administradores persistentes que necesita la partida. El nivel está integrado en `Assets/Scenes/Game.unity`; los objetos de lluvia están inicialmente desactivados y se activan durante la partida.

Para saltar directamente al nivel 4, usar el menú superior de Unity **Crossover > Pruebas > Probar nivel 4**, fuera de Play Mode. El acceso inicia automáticamente la partida con los administradores, la iluminación nocturna y la lluvia. Al detener Play Mode se borra la selección temporal; una partida normal vuelve a empezar en el nivel 1. El menú y la selección de prueba solo existen en el editor y se excluyen de la versión compilada.
