# Simulacro de incendio en la FICCT

## Video demostracion corto
[Video youtube][https://youtu.be/DkBnWqMjf6c]

## Link al ejecutable
https://drive.google.com/file/d/1Dsrigy0MH6sRp7lTW6nuY0vOEI-qw1xt/view?usp=sharing

Simulacro de incendio en primera persona hecho en Unity, ambientado en la FICCT. El jugador debe moverse por el edificio durante una emergencia, apagar fuegos pequeños, rescatar a personas atrapadas y llegar al punto de encuentro antes de que el fuego lo impida.

## Cómo jugar

1. Abrir el ejecutable (build) o cargar la escena `Escenario.unity` en Unity y pulsar *Play*.
2. Al inicio, las personas caminan con normalidad por el edificio.
3. Al activarse la alarma, las luces normales se apagan, las señales de salida empiezan a parpadear y las personas evacúan hacia el punto de encuentro.
4. El jugador debe apagar los fuegos pequeños, liberar a las personas atrapadas y salir del edificio.
5. Al terminar, aparece la pantalla de resultados.

## Controles

| Acción | Tecla / botón |
|---|---|
| Recoger el extintor (color rojo) | **E** |
| Liberar a una persona atrapada | **E** |
| Usar el extintor | **Clic izquierdo del mouse** (mantener presionado) |
| Activar la evacuacion | **F** |

## Misiones

1. **Apagar los fuegos:** recoger el extintor rojo con `E` y usarlo con el clic izquierdo apuntando al fuego. Solo se apagan los fuegos pequeños; los grandes no se pueden apagar y obligan a evacuar.
2. **Rescatar a las personas atrapadas:** acercarse a cada persona atrapada y presionar `E` para liberarla. Una vez libre, evacúa hacia el punto de encuentro.

## Resultados

Al terminar el simulacro se muestra una pantalla con las personas salvadas, las que no se salvaron, el tiempo utilizado, el puntaje final y si el simulacro fue un **éxito** o un **fracaso**. El simulacro es exitoso solo si el jugador llega a la zona segura.

---

## Dónde está implementado cada requerimiento

### 1. Ambiente de la FICCT
- **Escenario:** la escena `Escenario.unity` contiene aulas, pasillos, escaleras, paredes y pisos armados con prefabs.
- **Salidas y punto de encuentro:** las señales `SenalSalida_01` a `SenalSalida_04` marcan las salidas. La zona segura está en `ZonaSegura.cs`: cuando una persona entra en ella, se registra como salvada.
- **Colisiones y límites:** `LimiteEscenario.cs` evita que el jugador salga del escenario.

### 2. Personas en movimiento
- **Evacuación:** `PersonaEvacuando.cs` usa un `NavMeshAgent` que lleva a cada persona hasta el punto de encuentro cuando se presiona la `F`.
- **Actividad antes de la alarma:** `PersonaMovimientoAleatorio.cs` hace que cada persona camine entre destinos aleatorios sobre el `NavMesh`, con pausas de 1 a 3 segundos. Al activarse la evacuacion, este movimiento se bloquea.
- **Conteo de personas:** `GameManager.cs` busca automáticamente todas las personas de la escena y lleva la cuenta de las salvadas.

### 3. Misiones extra
- **Personas atrapadas:** `PersonaAtrapada.cs`. Al empezar la evacuacion, la persona queda bloqueada por madera; al presionar `E` cerca de ella se libera y empieza a evacuar.
- **Alarma:** al presionar `F`, `GameManager.cs` activa la evacuacion y pone a las personas en marcha.
- **Pantalla de resultados:** el método `Terminar()` de `GameManager.cs` calcula el resultado y lo muestra.

### 4. Nuevas implementaciones
- **Extintor:** `ExtintorRecogible.cs` permite recogerlo con `E`. `Extintor.cs` lanza un *raycast* desde la cámara mientras se mantiene el clic izquierdo y reproduce las partículas del chorro; si el rayo toca un fuego, lo va apagando.
- **Fuego y humo:**
  - `Fuego.cs` controla las llamas, el humo propio de cada fuego, la luz, el sonido, el daño al jugador y el apagado. Los fuegos marcados como grandes no se pueden apagar.
  - `HumoAmbiente.cs` aumenta poco a poco la niebla de la escena para simular el humo.
  - `SaludJugador.cs` descuenta vida al jugador cuando está en el fuego.
- **Señalización con Shader Graph:** `ShaderSenalSalida.shadergraph` define el color de la señal, `MatSenalSalida.mat` lo usa como material y `SenalSalidaEmergencia.cs` hace que parpadee al empezar la emergencia.
- **Iluminación de emergencia:** `SistemaIluminacionEmergencia.cs` apaga todas las luces normales una sola vez y activa el parpadeo de las señales. `LucesAlarma.cs` maneja las luces de alarma.

---

## Scripts principales

| Script | Función |
|---|---|
| `GameManager.cs` | Alarma, conteo de personas y resultados |
| `PersonaEvacuando.cs` | Evacuación con NavMesh |
| `PersonaMovimientoAleatorio.cs` | Caminata antes de la alarma |
| `PersonaAtrapada.cs` | Personas que hay que liberar |
| `Extintor.cs` / `ExtintorRecogible.cs` | Uso y recogida del extintor |
| `Fuego.cs` | Fuego, daño y apagado |
| `HumoAmbiente.cs` | Niebla de humo |
| `SaludJugador.cs` | Vida del jugador |
| `SistemaIluminacionEmergencia.cs` | Luces de emergencia |
| `SenalSalidaEmergencia.cs` | Parpadeo de señales de salida |
