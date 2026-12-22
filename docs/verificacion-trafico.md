# Verificación del patrón del nivel 5

El nivel usa una secuencia completa de 96 vehículos, ejecutada una sola vez. Sus emisiones duran 61,37 segundos; antes eran dos vueltas de 42,4 segundos con bloques similares dentro de cada vuelta. Se conservan los 96 vehículos totales, con un nuevo orden, mezcla de modelos y tiempos.

Se comprobaron todas las ventanas consecutivas del asset, sin limitar el análisis a bloques alineados: no se repiten secuencias de 8 carriles ni estructuras de 10 carriles equivalentes al intercambiar sus nombres. Por orden de llegada al centro del cruce tampoco se repiten secuencias de 6 carriles ni estructuras equivalentes de 8. Esto verifica variedad más allá de cambiar los tipos de auto o las pausas de un bloque copiado.

La presión se midió en Unity cada 0,02 segundos, consultando los colliders reales contra la cápsula del personaje colocada en cada casilla. El intervalo se toma entre amenazas sucesivas sobre una casilla inmóvil; no incluye la espera inicial hasta la primera llegada ni el retiro final del último auto.

| Casilla | Mayor intervalo interno anterior | Nuevo | Amenazas nuevas |
| --- | ---: | ---: | ---: |
| Superior izquierda | 3,76 s | 1,72 s | 50 |
| Superior derecha | 3,18 s | 1,90 s | 51 |
| Inferior izquierda | 3,82 s | 1,70 s | 45 |
| Inferior derecha | 4,54 s | 1,76 s | 46 |

Los 96 autos completaron el patrón con cero pasos de física detenidos y cero solapamientos entre vehículos. Se comprobaron desplazamientos y Physics.ComputePenetration durante toda su vida. La secuencia normal desde el nivel 5 hasta la entrada al 6 también emitió sus 96 autos sin frenadas ni solapamientos, incluido el tráfico adelantado de la transición 5→6. En esa prueba de flujo se desactivó el daño al personaje para observar todo el tramo.

Por separado se encontró un recorrido que respeta GridMovement.Move, GridMovement.Jump, la velocidad y la duración real del salto. La planificación incluyó 2,5 cm de margen espacial y dos pasos de física de margen temporal. Se reprodujo completo con el collider y PlayerCollision activos y sin perder vidas.

El cambio de escena se limita a configurar una repetición del nivel 5. Los archivos comprobados en Unity coinciden con los entregados.
