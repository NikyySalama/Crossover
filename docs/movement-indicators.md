# Indicadores de movimiento sobre el suelo

Abrir `Assets/Prefabs/MainCharacter.prefab`, seleccionar la raíz y ajustar **Player Movement Indicators**. Las instancias de Game heredan la configuración en los tres niveles.

Los indicadores son piezas 3D con espesor real, esquinas levemente redondeadas y un borde superior biselado, orientadas hacia la celda de destino. Su base queda cerca del asfalto. Los cuatro objetos reutilizan una malla cerrada y un material compartido, sin colliders. No utilizan Canvas, billboards, texturas ni coordenadas de pantalla. Su tamaño, grosor y separación se expresan en unidades del mundo; la cámara aplica la misma perspectiva que al escenario.

## Parámetros

- **Arrow Material**: `Assets/Materials/GroundMovementArrow.mat`, ya asignado en el prefab. Referencia directa para incluir el shader en builds.
- **Surface Offset**: separación mínima entre la base de la pieza y la superficie de la grilla (0,005), para evitar superposición con el asfalto. No controla el espesor.
- **Arrow Size In World Units**: escala de la malla en unidades del mundo (0,56); el chevron ocupa el 90 % de su ancho. Usa un nombre serializado diferente al antiguo tamaño en píxeles para no heredar overrides de UI (por ejemplo, 24).
- **Arrow Thickness In World Units**: espesor físico de la pieza (0,14), independiente del ancho y de la distancia al asfalto. La pulsación escala el cuerpo completo manteniendo su base en el mismo plano.
- **Horizontal / Upper / Lower Separation**: distancia desde el centro de la celda hacia el destino (0,68 / 0,76 / 0,68). Son direcciones de grilla, independientes de la rotación del personaje. Se limita la separación al recorrido disponible reservando espacio para la animación.
- **Arrow Color**: color del cuerpo. Su alfa controla la opacidad de la pieza completa, junto con Opacity.
- **Outline Color**: color opcional del bisel. Su alfa controla la intensidad del tintado: **A = 0** conserva el color del cuerpo en el bisel, **A = 1** aplica el color del borde y los valores intermedios mezclan ambos colores. No perfora la malla ni deja una franja transparente. El prefab viene con A = 0, sin borde pintado.
- **Outline Width**: grosor geométrico del contorno como fracción del tamaño (0,022). Se puede cambiar durante Play Mode; solo se reconstruye la malla cuando cambia el valor, sin crear nuevos objetos ni materiales.
- **Corner Rounding**: redondeo leve de las esquinas como fracción del tamaño (0,055). Afecta punta, extremos y muesca; 0 recupera las esquinas angulares. Se puede ajustar durante Play Mode sin recrear objetos.
- **Shadow Intensity**: intensidad de las sombras reales que recibe el material (0,95). Ya no controla un relieve dibujado.
- **Opacity**: opacidad global.
- **Animation Speed**: ciclos completos por segundo (1).
- **Displacement Amplitude**: desplazamiento hacia el destino como fracción del tamaño (0,10).
- **Pulse Intensity**: aumento máximo de escala (0,06).
- **Minimum Idle Opacity**: mínimo de la pulsación de opacidad (0,95), para mantener contraste.
- **Appearance / Disappearance Duration**: segundos del fade (0,15 / 0,1).

La versión sobre el suelo no necesita **World Camera** ni **Visual Root**.

## Funcionamiento

`Assets/Scripts/Player/Movement/PlayerMovementIndicators.cs` reutiliza la consulta de destinos de `GridMovement.TryGetMoveTarget`. Esta consulta comparte el cálculo de índices con el movimiento real. `CurrentCellPosition` permite ubicar los marcadores sin duplicar la geometría de las grillas ni depender de los bounds animados del modelo.

Los indicadores solo aparecen con la estrategia de grilla activa, input y movimiento habilitados, sin desplazamiento/salto ni pausa, derrota o victoria. El fade conserva el último anclaje al iniciar un movimiento, evitando que las flechas salten al siguiente casillero antes de desaparecer. Las interpolaciones se pueden invertir sin acumular corutinas ni retrasar los controles.

`Assets/Scripts/Player/Movement/GroundArrowMesh.cs` parte de una silueta de seis esquinas y suaviza cada esquina con una curva cuadrática de cuatro segmentos. Construye una malla cerrada con cara superior celeste, borde biselado azul oscuro, paredes laterales y base, con 300 vértices y 176 triángulos en la configuración predeterminada. Las caras superiores, laterales, biseladas e inferiores tienen normales geométricas propias; los laterales reciben el mismo color base y su diferencia de iluminación es real. La triangulación por recorte de orejas respeta la muesca del chevron y su redondeo. No hay borde blanco, degradado ni una sombra pintada.

`Assets/Materials/GroundMovementArrow.shader` aplica iluminación difusa mate de URP: ambiente/probes, luz principal, luces adicionales, cookies y mapas de sombras. Incluye variantes para Forward/Forward+ y sombras suaves. Los faroles y faros se evalúan por píxel incluso con luces adicionales configuradas por vértice. No tiene emisión ni un mínimo de luminosidad artificial: el color varía con la iluminación y se oscurece bajo sombras. El contorno también recibe la misma iluminación.

Los marcadores reciben y proyectan sombras reales, igual que otros objetos del escenario. El pass ShadowCaster utiliza el volumen cerrado de la malla. La sombra se desvanece con la opacidad mediante dithering en el mapa de sombras y desaparece al ocultarse el renderer. Su dirección y suavidad dependen de las luces del nivel; no se agrega una sombra dibujada ni luces al juego.

El material comprueba y escribe profundidad, para resolver correctamente la oclusión entre las propias caras de la pieza. Vehículos y edificios pueden ocultar las flechas cuando se interponen.

Los cuatro objetos se crean una sola vez y usan MaterialPropertyBlock para animar color/opacidad sin instanciar materiales. No se agregan luces, colisiones, raycasters ni dependencias. La malla y la raíz se liberan al destruir al jugador o descargar la escena.

Los colores de los indicadores se controlan desde **Player Movement Indicators** en la raíz del personaje. Los cambios de RGB/alfa se envían a los renderers en cada actualización durante Play Mode. Los overrides de esa instancia tienen prioridad sobre el prefab. Opacity = 0 o Arrow Color A = 0 deshabilitan el renderer y su sombra; el shader también descarta los fragmentos invisibles para no escribir profundidad.

## Verificación

La revisión se ejecuta en una copia aislada de Unity 6000.3.21f1 dentro de `.arrows-review/`, ignorada por Git. El verificador controla el flujo y deshabilita el daño solamente en esa copia; el tráfico mantiene sus scripts reales. Las capturas renderizan los marcadores con la misma cámara y postprocesado que el escenario. Solo el HUD existente se convierte temporalmente a Screen Space Camera para incluirlo en el RenderTexture.

La verificación cubre:

- Cuatro celdas en cada una de las tres intersecciones: direcciones permitidas, orientación hacia el destino, plano horizontal, altura y ubicación sobre el recorrido.
- Movimientos consecutivos, salto, regreso al reposo, input deshabilitado, transición, pausa, derrota y victoria.
- Cuatro marcadores con malla/material compartidos, sin colliders ni Canvas, shader compatible, deshabilitación/reactivación del componente y limpieza al descargar la escena.
- Capturas con tráfico de día y de noche en 1707×921, 1280×720, 1024×768 y 2560×1080; revisión visual del contraste y la separación respecto al personaje.

Informe y capturas actuales: `.arrows-review/outline-fix/`. Log: `.arrows-review/outline-fix.log`. Las pruebas adicionales comprueban grosor físico, proximidad de la base al asfalto, volumen positivo, malla cerrada sin aristas abiertas, normales y orientación de todas las caras. También comprueban respuesta del material a luces, recepción de sombras, proyección de la sombra del volumen y cambios de colores/opacidad desde los campos del componente. Durante el arranque puede aparecer una excepción del indexador de búsqueda del Editor, ajena al sistema de indicadores.

Última ejecución: **65 comprobaciones aprobadas**, sin errores de compilación C#/shader ni excepciones del componente. La malla tiene volumen positivo de 0,204 en su espacio normalizado; todas sus aristas tienen dos caras adyacentes y las normales apuntan al exterior. Se verificó un espesor visible de 0,14 unidades y una separación al suelo de 0,005. La prueba controlada midió luminancia 0,528 con luz direccional, 0,010 sin luz y 0,010 bajo una sombra completa; al desactivar la recepción de sombras recuperó 0,528. Una luz puntual adicional produjo 0,787. La sombra del volumen redujo la luminancia del suelo de 0,847 a 0,066, y desapareció al llevar la opacidad a cero. Las imágenes `probe-*.png` documentan esas mediciones y no alteran la iluminación del juego.

Regresión del Inspector: se verificaron cambios de Outline Color rojo/verde y alfa en vivo, Opacity = 0 y Arrow Color A = 0. Las pruebas renderizadas confirmaron bordes rojos y verdes con A = 1; con el valor guardado en la escena (gris RGB 0,4339623 y A = 0), el bisel se rellena de celeste sólido, sin hueco transparente ni franja pintada. Las capturas `probe-outline-*.png` muestran esos casos.

Corrección de migración: se retiró el override `arrowSize: 24` de `Game.unity`, que provenía de la versión en píxeles. El nuevo campo `arrowSizeInWorldUnits` no usa `FormerlySerializedAs`, para impedir que valores antiguos se interpreten como metros. Se repitió la verificación con una copia actualizada de la escena y sus overrides de animación: tamaño heredado de 0,56, rechazo del antiguo `arrowSize: 24`, escala de los marcadores inferior a una unidad durante la pulsación, doce posiciones, estados y resoluciones aprobados. Log: `.arrows-review/scale-fix.log`.
