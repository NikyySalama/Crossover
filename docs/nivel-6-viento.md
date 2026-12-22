# Nivel 6: viento, hojas y árboles caídos

El sexto cruce está en x=180 y se alcanza por `TransitionLevel5_6`. Al completarlo continúa hacia el nivel 7. Se conserva el día; la victoria definitiva ocurre al terminar el nivel 8.

`Level6WindAndTrees` contiene `WindTreeController`. Una ráfaga de sonido y hojas anuncia cada árbol: primero hay 2,2 segundos de aviso y después el árbol entra desde fuera del cruce, a 12 unidades del centro y 6,5 unidades por segundo. Las hojas son mallas pequeñas que giran y se desvían con ruido por la pista. Durante el aviso, `ForegroundWindLeaves` emite además hojas de primer plano a distancias variables de 1,8 a 3 unidades de la cámara y tamaños de 0,28 a 0,46. Usa tres mallas curvas con nervadura central y tallo, con giro aleatorio y turbulencia suave. Cruzan rápidamente la imagen y la tapan parcialmente; su duración se calcula según el recorrido para que salgan por el borde. Estas hojas dejan de emitirse antes de que llegue el árbol. El sonido respeta el mezclador SFX.

El árbol caído deriva del modelo `tree-small.fbx` ya usado en la ciudad, con su material original. Tiene 3,3 unidades de largo y gira sobre su eje longitudinal mientras avanza. Usa dos BoxCollider ajustados a la malla: `TrunkCollider` mide aproximadamente 0,174 × 0,151 × 2,2 unidades y `CrownCollider`, 0,7 × 0,7 × 1,1 unidades en el escenario. Ambos son triggers bajo `RollingVisual`, por lo que giran con el árbol y comparten el Rigidbody de la raíz. La raíz ya no tiene la caja que cubría todo el árbol. Al terminar la pasada se desactivan los dos colliders. El árbol conserva su altura y grosor, con una longitud reducida al 55 % de la anterior.

La colisión usa el volumen físico del personaje: permanecer en el suelo quita una vida, un salto a tiempo evita el contacto y saltar demasiado pronto puede terminar en golpe al aterrizar. Cada árbol solo puede quitar una vida al mismo personaje y se respeta la invulnerabilidad existente.

`Level6WindTreeTrafficPattern.asset` distribuye 96 autos entre las cuatro calles durante 51,6 segundos. Se conservan el tipo y el orden de vehículos dentro de cada carril, pero se desfasan las emisiones entre calles para que los autos perpendiculares no coincidan en el cruce ni activen mutuamente sus detectores delanteros. Los tiempos consideran los colliders de cada modelo y el alcance del detector. Los seis avisos de árbol conservan sus direcciones y sus tiempos: 0, 8,6, 17,2, 25,8, 34,4 y 43 segundos. La dificultad requiere cambios de casilla y saltos durante el flujo de vehículos, sin depender de congestiones entre autos.

La pausa detiene los árboles, las hojas y el sonido. Al perder, ganar o detener el patrón se eliminan los obstáculos activos. El nivel no puede terminar mientras quede un árbol de su secuencia atravesando el cruce.

Para probarlo directamente, usar **Crossover > Pruebas > Probar nivel 6** en Unity. El acceso es exclusivo del editor y se limpia al detener Play Mode.
