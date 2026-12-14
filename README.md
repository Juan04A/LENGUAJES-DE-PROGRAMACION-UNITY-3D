# Prototipo 3D de conducción – Unity
Materia: Lenguajes de Programación | Periodo: 2026-2 | Estado: Completado

Prototipo 3D en **Unity 6** con **C#**, basado en el *Prototype 1* de Unity Learn. El jugador conduce un vehículo por un circuito con obstáculos y barreras mientras caen rocas frente a él. La cámara lo sigue en tercera persona.

## Capturas / Demo
![Vista principal](docs/screenshots/main.png)

![Rocas cayendo frente al vehículo](docs/screenshots/rocas.png)

## Funcionalidad
- [x] Vehículo controlable, cámara en tercera persona que lo sigue y primeros obstáculos [Commit](https://github.com/Juan04A/LENGUAJES-DE-PROGRAMACION-UNITY-3D/commit/18b607ea503177d0d3d3d9c77e5f2380023c7924)
- [x] Circuito con obstáculos y barreras, y generador de rocas que caen delante del jugador [Commit](https://github.com/Juan04A/LENGUAJES-DE-PROGRAMACION-UNITY-3D/commit/c9a47dfb10c9ac618d00218d4013c011eda6e194)

## Tecnologías
`C#` | `Unity 6 (6000.6.8f1) · URP` | `—` | `Unity Hub`

## Ejecución
Requisitos: [Unity Hub](https://unity.com/download) con el editor **6000.6.8f1**. Unity Hub ofrece instalarlo al abrir el proyecto.

```bash
# Instrucciones paso a paso
git clone https://github.com/Juan04A/LENGUAJES-DE-PROGRAMACION-UNITY-3D.git
```

1. En Unity Hub: **Add → Add project from disk** y selecciona la carpeta clonada.
2. Abre la escena `Assets/Scenes/Prototype 1` y presiona **Play ▶**.

**Controles:** `W` / `S` o `↑` / `↓` para avanzar y retroceder · `A` / `D` o `←` / `→` para girar.

## Métricas de Progreso
| Indicador | Valor |
|---|---|
| Commits totales | 5 |
| Issues/PRs fusionados | 0/0 |
| Cobertura de pruebas | 0 % (probado de forma manual en el editor) |
| Última actualización | 2026-12-13 |

## Reflexión y Aprendizajes
- **Habilidades desarrolladas:** armar una escena 3D, mover objetos con `Transform` (`Translate` y `Rotate`), crear objetos en tiempo de ejecución con `Instantiate`, agregar física con `Rigidbody` y programar una cámara de seguimiento.
- **Qué funcionó bien:**
  - **Cámara.** Multiplicar la rotación del vehículo por el desplazamiento (`player.transform.rotation * offset`) hace que la cámara se mantenga siempre detrás del vehículo, aunque gire.
  - **Rocas.** Se generan en relación con la posición y la dirección del jugador, así que siempre caen delante de él. Con `Destroy(roca, 10f)` se eliminan solas y no se acumulan objetos en la escena.
- **Qué se podría mejorar:**
  - El vehículo se mueve con `transform.Translate`, que ignora la física. A alta velocidad puede atravesar obstáculos o chocar de forma extraña. Moverlo con `Rigidbody` (`AddForce` o `MovePosition` en `FixedUpdate`) sería más realista.
  - En *Build Settings* figura una escena `SampleScene` que ya no existe, en lugar de `Prototype 1`. Hay que corregirlo para que el juego se exporte bien.
  - `InvokeRepeating("SoltarRocas", ...)` recibe el nombre del método como texto. Si el método se renombra, deja de funcionar sin dar error. Una corrutina sería más segura.
  - El `Rigidbody` de las rocas se agrega por código cada vez que aparece una. Es más limpio configurarlo directamente en el prefab.
- **Conceptos clave aplicados de la materia:**
  - **`Update`, `LateUpdate` y `FixedUpdate`:** la entrada del jugador se lee en `Update`. La cámara se mueve en `LateUpdate` para que siga al vehículo después de que este se mueva, lo que evita temblores. La física corre en `FixedUpdate`.
  - **Independencia de los FPS:** multiplicar por `Time.deltaTime` hace que el vehículo avance a la misma velocidad sin importar cuántos fotogramas por segundo tenga el equipo.
  - **Vectores y cuaterniones:** las posiciones se combinan con `Vector3` y los ejes locales del vehículo (`forward` y `right`), y las rotaciones se aplican con cuaterniones.
