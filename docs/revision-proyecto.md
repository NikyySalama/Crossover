# Revisión integral del proyecto

Fecha: 18 de diciembre de 2026.

Base: `Assets/1.Clases/Consignas de evaluación - 2C_2026.docx`. Se revisaron los scripts propios de ejecución y editor, las escenas, prefabs, ScriptableObjects, shaders propios, configuración de escenas y dependencias de los assets. El código de paquetes de terceros se revisó como integración.

El autor confirmó que **Unity 6000.3.21f1 está aceptado** y que los objetivos personalizados de la entrega final consisten en los **climas que aumentan la dificultad entre niveles**. Esas dos aclaraciones forman parte de esta evaluación.

## Cumplimiento de la consigna

| Requisito | Evidencia en el proyecto |
| --- | --- |
| Pitch de venta | Texto de presentación en `README.md`; la exposición oral queda a cargo del equipo |
| Assets organizados y prefabs | Carpetas por responsabilidad; prefabs de personaje, vehículos, ciudad, farolas, árbol y tornado |
| Al menos tres componentes con movimiento, rotación, creación o destrucción | `GridMovement`, `VehicleMovement`, `VehicleSpawner`, `RollingTreeHazard`, `VehicleDestroyZone` |
| Texturas, música y al menos dos SFX | Materiales y texturas del escenario; música de menú, partida y derrota en Resources; diez efectos vinculados en `AudioManager`, además del ambiente climático |
| Cinemachine | Cámaras de etapas, transiciones y victoria; `LevelFlowManager` coordina los cambios con `CinemachineBrain` |
| Entrada del jugador | `PlayerInputManager`, flechas y espacio; teclado para pausa y navegación. El proyecto admite la entrada clásica utilizada en los apuntes |
| Colisiones y triggers con reacción | Vehículos y árboles dañan; zonas retiran vehículos; nieve comprueba impactos; tornado causa derrota |
| Carga asincrónica de escenas | `ScenesAdministrator` y `LoadingController` usan `SceneManager.LoadSceneAsync` |
| Strategy | `IPlayerMovement`, `PlayerMovementContext`, `GridMovement` y `TransitionMovement` |
| Manager | `GameManager`, `AudioManager`, `ActionsManager`, `EventQueueManager`, `LevelFlowManager` |
| Scrolling y Layout Group | Modal de información del menú con `ScrollRect` y grupos de distribución |
| Tres o más eventos Actions/Delegates | Doce eventos en `ActionsManager`; también eventos de progreso, tráfico, transición e iluminación |
| Menú, juego y cierre | Escenas `Menu`, `Game`, `GameOver`; victoria con interfaz y cámara propias dentro de `Game` |
| Command y Event Queue | `MoveCommand`, `JumpCommand`, `ICommand` y las colas de `EventQueueManager` |
| Flyweight | Las instancias de vehículos comparten ScriptableObjects de estadísticas y detección; los datos de configuración se separan del estado de cada instancia |
| Animación por código y Animator | Movimiento de nubes, árbol, tornado, corazones e indicadores; Animator del personaje y de los carteles del HUD |
| HUD | Vidas, nivel actual, progreso, cuenta regresiva y victoria |
| Escena de carga asincrónica | Escena `Loading`, barra de progreso y confirmación al iniciar una partida |
| Luces | Ciclo día/noche, farolas, luces de vehículos y circuito de farolas defectuosas del nivel 8 |
| Gravedad y partículas | Física de derrota con gravedad; lluvia, salpicaduras, hojas, nieve, polvo, impacto y confeti |
| Raycasting | `VehicleMovement.IsCarAhead` detecta otros vehículos |
| Objetivos personalizados | Niveles 4 a 8 con obstáculos y efectos climáticos diferenciados, detallados en los documentos de cada nivel |
| Proyecto y ejecutable Windows | Proyecto fuente y build en `Builds/Windows-Audit/`; compilación final exitosa, sin errores ni advertencias |

## Correcciones realizadas

- Restaurados los patrones completos de los niveles 1, 2 y 3. Estaban asignados al patrón de prueba `EmptyLevel1`, de tres pasos. Se conservaron las repeticiones configuradas en cada nivel.
- Separados los nueve scripts climáticos en `Core/Weather`, conservando sus GUID y referencias serializadas.
- Normalizado el formato de esos scripts: bloques explícitos, instrucciones separadas e indentación consistente. Agregado `.editorconfig` para el código propio.
- Eliminados `FlyingDebrisHazard` y las ramas de colisión del objeto volador retirado. No quedaban assets que usaran ese script.
- Eliminados campos y trabajo sin efecto: seguimiento de reflejos que nunca se consultaba, contador de hojas sin uso y segundo recorrido redundante para calcular la longitud de una transición.
- Habilitada la carga asincrónica también al entrar en la escena `Loading`. La navegación ignora nuevas solicitudes mientras ya está cargando una escena, evitando cargas superpuestas por clics o teclas repetidos.
- Hecha explícita la comparación de identidad al seleccionar la estrategia de movimiento, evitando la comparación ambigua entre interfaz y objeto Unity.
- Retirada de Build Settings la entrada deshabilitada de `Info.unity`, cuyo archivo ya no existía. La información actual está en el modal del menú.
- Retiradas siete referencias rotas de un bloque obsoleto de depuración de volúmenes de luz en `PC_Renderer`. URP 17 declara ese bloque antiguo como obsoleto; las opciones activas del renderer permanecen configuradas.
- Eliminados nueve subobjetos de efectos de prueba de `DefaultVolumeProfile` que no tenían scripts válidos ni estaban referenciados por su lista de componentes.
- Retirados tres slots de texturas antiguas en `MenuSkybox`; su shader actual usa la textura válida de `_Tex`.
- Actualizada la documentación para ubicar la victoria al terminar el nivel 8 y documentar la estructura final.

## Validación

La revisión se ejecuta en una copia aislada para conservar la sesión abierta del editor. En el recorrido automático se desactivan los colliders del personaje únicamente desde el controlador temporal de pruebas, para poder observar todas las etapas sin morir. Las comprobaciones de daño posteriores usan una partida nueva con sus colliders normales.

Se comprueban carga de audio y escenas, unicidad de managers persistentes, ocho intersecciones y siete transiciones, activación de cada clima, reflejo planar, amanecer, noche final, titileo, pausa, victoria y reinicio. Se comprueban por separado impacto de nieve, penalización al entrar y salir, derretimiento, invulnerabilidad y derrota por tornado con vidas restantes.

El recorrido con los patrones restaurados completó **18 comprobaciones**, sin errores de ejecución del juego. Se inspeccionaron **81 archivos C# propios** y, al incluir los materiales en la inspección final, **89.631 objetos serializados** entre escenas, prefabs y configuraciones. La búsqueda adicional de GUID recorrió 1.047 archivos de assets y metadatos para localizar también referencias antiguas y subobjetos huérfanos que no aparecen como componentes activos. Se comprobaron nueve vínculos de eventos de interfaz y 284 dependencias de las escenas habilitadas.

La build final de Windows x86_64 terminó con **0 errores y 0 advertencias**. El ejecutable arrancó en segundo plano y permaneció abierto durante doce segundos sin excepciones de inicio; esta comprobación se hizo sin renderizado, mientras que el recorrido de niveles en el editor sí usó renderizado para verificar los reflejos.

Archivos para ejecutar y entregar:

- `Builds/Windows-Audit/Crossover.exe`, junto con las carpetas y bibliotecas que generó Unity.
- `Builds/Crossover-Windows-Audit-x64.zip`, de aproximadamente 73 MB. Incluye los archivos de ejecución y excluye la carpeta de depuración de Burst marcada `DoNotShip`.

La comprobación final de diferencias con `git diff --check` terminó sin errores. Los scripts movidos conservaron exactamente sus archivos `.meta`; la copia usada para validar coincidía con los scripts propios del proyecto.

## Observaciones y límites

- Las demos de `BOXOPHOBIC/Utils/Scene` incluyen componentes faltantes de otras configuraciones de renderizado y un material ausente. Son recursos de demostración externos; no están en las escenas habilitadas ni son dependencias del juego. No se modificaron los archivos originales del paquete.
- La inspección de materiales externos también encuentra once slots de texturas heredadas sin resolver. Entre ellos están los slots antiguos del material nocturno del paquete; su cubemap activo en `_Tex` es válido y su shader actual no utiliza esos slots antiguos. Estos hallazgos se distinguen de las referencias activas de los scripts y de los errores de compilación.
- En la copia del editor apareció una excepción interna de `UnityEditor.Search.SearchDatabase` durante la indexación. Se distingue de los errores de scripts del juego y se registra separadamente.
- Las pruebas automáticas de progresión no certifican el balance de dificultad ni sustituyen jugar con los controles normales. Tampoco son una medición de rendimiento en todas las computadoras.
- La consigna exige una defensa individual del trabajo. El código y esta matriz permiten ubicar los patrones y sistemas para preparar esa explicación.

## Comprobación manual antes de entregar

1. Ejecutar la build desde el menú y comprobar los controles, pausa y regreso al menú.
2. Revisar música y efectos con los dos controles de volumen, incluyendo los sonidos de clima.
3. Jugar los niveles 1 a 3 con sus patrones completos y comprobar la progresión de dificultad.
4. En los niveles climáticos, comprobar legibilidad del tráfico, salto de árboles y avisos de nieve y tornado.
5. Comprobar derrota, reintento y victoria con las opciones de navegación.
6. Entregar toda la carpeta generada por Unity junto con el proyecto fuente.
