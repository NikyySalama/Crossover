# Nivel 5: viento y nubes

El quinto cruce está en x=144 y se alcanza por `TransitionLevel4_5`. Al completarlo continúa hacia el nivel 6; la victoria definitiva ocurre al terminar el nivel 8.

Durante el trayecto, `DayNightController` usa la posición sobre la nueva ruta para volver progresivamente de noche a día. Cambian el cielo, la luz principal, la iluminación ambiente, las luces nocturnas y la intensidad de las reflexiones. La lluvia se desvanece al abandonar el nivel 4 y deja de controlar la niebla para permitir el amanecer. El nivel 5 empieza completamente de día.

`Level5WindClouds` contiene `WindCloudController`. Cada ciclo tiene 6,5 segundos despejados, un aviso de viento de 0,8 segundos y una ventana de pasada de dos nubes durante 3,8 segundos. Llegan desde fuera de cámara; la ocultación de cada zona dura menos que la pasada completa. Las dos nubes tienen distinto tamaño, altura y separación.

Las trayectorias se mezclan en grupos de cinco: calle horizontal, calle perpendicular, dos diagonales y una pasada próxima a la cámara. Cada grupo incluye las cinco opciones y no repite inmediatamente la última del grupo anterior. El sentido, el desplazamiento lateral, la altura y una pequeña curvatura varían en cada ráfaga. La pasada próxima cruza un plano frente a la cámara en unos 2,7 segundos, con nubes de menor tamaño y distancia suficiente para evitar recortes por el plano cercano. Sus mallas mantienen la orientación en el mundo, sin convertirse en imágenes que miran a la cámara.

Las nubes son mallas 3D derivadas de dos modelos CC0 de Quaternius, con formas agrupadas, normales suavizadas y material mate URP/Lit. Mantienen su orientación en el mundo, reciben iluminación y sombras del escenario y proyectan sombras sobre el suelo. No usan planos que miran a la cámara ni tienen colisiones. Los originales, las mallas adaptadas y las fuentes/licencia están en `Assets/Models/Weather/Quaternius`.

El viento usa `WindGust.wav`, una ráfaga con entrada y salida gradual, conectada al mezclador de efectos SFX. La pausa detiene las nubes y pausa el sonido; al reanudar siguen desde su posición. Al ganar, perder o desactivar el controlador se ocultan las nubes y se detiene el viento.

`Level5WindTrafficPattern.asset` contiene una única secuencia de 96 autos que se ejecuta una vez. Sus emisiones duran 61,37 segundos, frente a los 84,8 segundos de las dos vueltas anteriores. Distribuye 52 autos cortos, 28 largos y 16 camiones entre las cuatro calles, con cambios de orden y ritmo a lo largo de todo el recorrido. No concatena bloques copiados: se verificaron las subsecuencias de carriles tanto por orden de aparición como por orden de llegada al cruce, incluyendo estructuras equivalentes con carriles intercambiados.

La secuencia mantiene presión sobre las cuatro casillas: el mayor intervalo interno medido entre amenazas es de 1,9 segundos, frente a 4,54 segundos antes. Los tiempos consideran las distancias de aparición, los colliders de cada modelo y el alcance del detector delantero para que los autos perpendiculares dejen despejar el cruce. El recorrido conserva movimiento, salto, vidas y colisiones normales. Las mediciones y la validación del patrón están en `docs/verificacion-trafico.md`.

Para probarlo directamente, usar **Crossover > Pruebas > Probar nivel 5** en Unity, fuera de Play Mode. El acceso existe solamente en el editor. Al detener la prueba se elimina la selección temporal y una partida normal vuelve a empezar en el nivel 1.
