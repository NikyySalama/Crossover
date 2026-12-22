# Crossover

Juego 3D de reflejos y supervivencia desarrollado en Unity 6000.3.21f1 para Windows.

## Pitch

Una ciudad, cuatro posiciones y cada vez menos tiempo para decidir. En Crossover tenés que esquivar autos, saltar obstáculos y atravesar ocho intersecciones mientras el clima se vuelve más peligroso. La lluvia oculta el tráfico, las nubes cruzan la cámara, el viento arrastra árboles y la nieve dificulta el movimiento. El último cruce combina tráfico, ráfagas y un tornado que termina la partida si te alcanza.

## Abrir y jugar

1. Abrir el proyecto con Unity **6000.3.21f1**.
2. Abrir `Assets/Scenes/Menu.unity` y entrar en Play Mode.
3. Elegir jugar y presionar espacio cuando termine la carga.

| Control | Acción |
| --- | --- |
| Flechas | Cambiar de cuadrante; izquierda/derecha cambian de carril durante los trayectos |
| Espacio | Saltar |
| P | Pausar o continuar |
| Escape | Volver al menú durante la partida |

En el editor, **Crossover > Pruebas > Probar nivel 4…8** permite iniciar directamente en uno de los niveles climáticos. La selección se borra al salir de Play Mode. Estos accesos están en `Assets/Editor` y se excluyen del ejecutable.

## Estructura del código

| Carpeta | Responsabilidad |
| --- | --- |
| `Assets/Scripts/Core/Commands` | Órdenes de movimiento y salto |
| `Assets/Scripts/Core/Events` | Eventos compartidos de la partida |
| `Assets/Scripts/Core/Managers` | Estado de juego, audio y cola de comandos |
| `Assets/Scripts/Core/Scenes` | Navegación y datos de carga |
| `Assets/Scripts/Core/Levels` | Etapas, progreso y ciclo día/noche |
| `Assets/Scripts/Core/Lighting` | Farolas, luces de vehículos y titileo |
| `Assets/Scripts/Core/Weather` | Lluvia, reflejos, nubes, viento, nieve y tornado |
| `Assets/Scripts/Player` | Movimiento, entrada, animación, vidas y derrota |
| `Assets/Scripts/Traffic` | Patrones, generación y comportamiento de vehículos |
| `Assets/Scripts/UI` | Menú, carga, HUD y cierre |
| `Assets/GameData` | Configuraciones compartidas y patrones de tráfico |

Los assets de terceros conservan sus carpetas y licencias. La atribución de los modelos de nubes está en `Assets/Models/Weather/Quaternius/SOURCES.md`.

## Build de Windows

La configuración usa estas escenas habilitadas: `Menu`, `Game`, `GameOver` y `Loading`. Para generar el ejecutable, abrir **File > Build Profiles**, seleccionar Windows y compilar para x86_64. Distribuir juntos el `.exe`, su carpeta `_Data` y los demás archivos generados por Unity.

La build generada durante la revisión se encuentra en `Builds/Windows-Audit/`. Para distribuirla, usar `Builds/Crossover-Windows-Audit-x64.zip`. Compiló sin errores ni advertencias. Las builds y los archivos temporales de revisión están excluidos de Git.

Ver [revisión de la consigna y validación](docs/revision-proyecto.md) y los documentos de cada nivel en `docs/`.
