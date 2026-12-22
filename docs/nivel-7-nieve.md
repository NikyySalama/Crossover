# Nivel 7: nieve y acumulaciones

El séptimo cruce está en x=216. Se llega por `TransitionLevel6_7`, con su recorrido, cámara, tráfico y progreso. Continúa de día y, al completarlo, comienza la transición nocturna al nivel 8, donde se alcanza la victoria definitiva.

`Level7Snow` contiene `SnowWeatherController`. La nevada usa copos pequeños de bordes suaves distribuidos por el escenario. Cada 4,5 segundos aproximadamente, mientras circula el tráfico, se elige un cuadrante entre las cuatro posiciones del jugador. Se prefieren los que están libres y se evita repetir la última caída.

Una marca celeste anuncia el lugar durante 0,8 segundos. Después, una bola de nieve de aproximadamente 1,2 unidades de diámetro cae durante 1,05 segundos. Si alcanza al personaje durante la caída, quita una vida y respeta la invulnerabilidad existente. Se comprueba todo el recorrido entre fotogramas para evitar que atraviese al personaje; cada bola puede dañarlo una sola vez. Al aterrizar, se desarma con una pequeña dispersión de nieve y deja un montículo que cubre ese cuadrante. La acumulación ralentiza sin quitar vidas ni bloquear físicamente al jugador.

El montículo empieza con 0,38 unidades de altura y se derrite en 11 segundos de juego. Su altura y superficie disminuyen; al llegar a cero desaparece. La velocidad de desplazamiento comienza en el 40 % de la habitual y vuelve gradualmente al 100 % según la cantidad restante de nieve.

`GridMovement` consulta la nieve de ambos extremos de cada paso: entrar y salir reciben la misma penalización. Conserva el origen durante todo el recorrido y actualiza el efecto mientras la nieve se derrite, incluso durante un movimiento. El salto conserva su altura y duración. Los otros niveles y las transiciones mantienen su velocidad habitual.

`Level7SnowTrafficPattern.asset` mantiene autos activos durante la nevada y las caídas, con 24 pasos separados por 2,2 segundos. El tráfico usa un carril por grupo de cuatro pasos, dejando espacio para maniobrar con el movimiento ralentizado.

La pausa congela las caídas, el derretimiento y las partículas. Al ganar, perder, salir del nivel o desactivar el controlador se limpian las bolas, los montículos y las partículas. La nevada aparece durante el nivel 7; las bolas empiezan cuando comienza su patrón de tráfico.

Para probarlo directamente en Unity: **Crossover > Pruebas > Probar nivel 7**. El acceso es exclusivo del editor y no se incluye en el juego final.
