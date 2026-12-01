# AGENTS.md

Guía para cualquier agente de IA que trabaje en este repositorio.

## Proyecto
Top-down shooter **3D** en **Unity 6 LTS (URP)**, con arquitectura **ligera** y buenas prácticas.
Es un **proyecto de aprendizaje**: el usuario lo construye desde cero, paso a paso, con la
guía del agente.

## Reglas
Lee y sigue **todas** las reglas de `.agents/rules/`, en orden:

1. [`00-modo-aprendizaje.md`](.agents/rules/00-modo-aprendizaje.md): **regla principal**. Enseñar, no hacer por el usuario.
2. [`01-arquitectura.md`](.agents/rules/01-arquitectura.md): capas, ensamblados y patrones.
3. [`02-estilo-csharp.md`](.agents/rules/02-estilo-csharp.md): convenciones de código.
4. [`03-unity-convenciones.md`](.agents/rules/03-unity-convenciones.md): carpetas, paquetes, física, prefabs.
5. [`04-testing.md`](.agents/rules/04-testing.md): tests EditMode de la lógica.
6. [`05-flujo-de-trabajo.md`](.agents/rules/05-flujo-de-trabajo.md): entorno, ciclo de cada paso, git y hoja de ruta.

Si dos reglas entran en conflicto, manda `00-modo-aprendizaje.md`.

## Estado actual
- Unity Hub (Flatpak) y Unity **6000.3.28f1** instalados. .NET SDK 10 y VS Code con C# Dev Kit.
- Git inicializado (rama `main`).
- Se descartó el Módulo 0 de C# en consola porque el usuario ya domina C#. Se borró `csharp/`;
  `WaveMath` quedó en el historial (commit `02a1522`) y se reescribirá en Unity con TDD.
- ✅ Paso 1: proyecto Unity 6.3 URP en `TopDownShooter/` (un solo repo en la raíz, `.gitattributes`
  en la raíz, Git LFS activo, paquetes de plantilla innecesarios eliminados).
- ✅ Paso 2: `Assets/_Project/` con `TopDown.Core` (noEngineReferences), `TopDown.Runtime` y
  `TopDown.Tests.EditMode`. VS Code se abre desde Unity mediante el wrapper
  `~/.local/share/unity-vscode/code` (`flatpak-spawn --host`), porque Unity corre en el sandbox de Flatpak.
- ✅ Paso 3: `WaveMath` (con `checked`) y `Health` en Core, con 28 tests EditMode. Decisión: recibir daño
  o curarse estando muerto es un **no-op** (es una situación normal del juego, no un error del programador).
  Los paquetes `com.unity.sdk.*`, `toolchain.*` y `sysroot.*` los restaura el editor: no se quitan.
- ✅ Paso 4: escena `Assets/_Project/Scenes/Arena.unity` (arena de 30×30 m dentro de `Environment`, con escala 1;
  cámara en (0, 20, -10) a 65°). Vistos: GameObject/Transform/componentes, YAML de la escena, fileID/GUID,
  transform local frente a global, cuaterniones.
- ✅ Paso 5a: materiales `Ground`, `Wall` y `Player` (URP/Lit). Visto con un `LifecycleProbe` temporal (ya borrado):
  orden del ciclo de vida, `Update` frente a `FixedUpdate`, serialización por nombre de campo (`FormerlySerializedAs`).
  El GameObject `Player` se borró: se recreará como prefab en el 5d.
- ✅ Paso 5b: `Assets/_Project/Input/PlayerControls.inputactions` (map `Gameplay`: Move, Aim, Fire; WASD por
  posición física) con clase generada `TopDown.Input.PlayerControls` en `Scripts/Runtime/Input/`.
  Se quitaron las Project-wide Actions de la plantilla. `TopDown.Runtime` referencia `Unity.InputSystem`.
- ✅ Paso 5c: `InputReader` (ScriptableObject, `Scripts/Runtime/Input/`; asset en
  `ScriptableObjects/Input/`) que implementa `PlayerControls.IGameplayActions` y expone `MoveChanged`,
  `FirePressed`/`FireReleased` y `AimPosition`.
- ✅ Paso 5d: `PlayerConfig` (asset en `ScriptableObjects/Config/`), `PlayerMovement` (velocidad en XZ,
  conserva la Y de la física) y `Prefabs/Player.prefab` (Rigidbody con Interpolate y rotación X/Z congelada),
  instanciado en `Arena`. Vistos: prefabs y overrides, lambdas que no se desuscriben, interpolación, backing fields.
- ✅ Paso 6: `PlayerAim` (rayo desde la cámara, `Plane.Raycast` a la altura del jugador, `MoveRotation`
  en `FixedUpdate`) y `Visor` sin collider en el prefab. La cámara se asigna como override en la instancia
  de la escena (un prefab no puede referenciar objetos de la escena). Vistos: conversión implícita
  `Vector2`→`Vector3`, constructor de `Plane`, cuaternión por defecto inválido.
- ✅ Paso 7a: disparo ingenuo. `WeaponConfig` (asset en `ScriptableObjects/Config/`), `Prefabs/Projectile.prefab`
  (trigger + Rigidbody sin gravedad) y `PlayerShooter` (`Instantiate` en cada disparo, cadencia con `Time.time`).
  Vistos: el `null` sobrecargado (`MissingReferenceException`, `?.` no lo respeta), no usar la API de Unity en
  inicializadores de campo, `[FormerlySerializedAs]` no serializa por sí solo, qué referencias van en el prefab y
  cuáles como override en la escena, y que el `Muzzle` dentro de la pared destruye la bala al instante.
- ✅ Paso 7b: medido con el Profiler (120 B y 0.11 ms por `Instantiate` en el editor) y migrado a
  `UnityEngine.Pool.ObjectPool<Projectile>` en `PlayerShooter`: 0 B por disparo en estado estable.
  `Projectile` avisa con el evento `Expired`, tiene un temporizador en `Update` y un guard `isInFlight`
  contra la doble devolución. Vistos: pares create/destroy y get/release, `SetActive` detiene `Update`,
  mover `rb.position` al reutilizar y fuga de balas en vuelo si muere el dueño del pool (`Clear()` es
  parcial; el pool debería vivir en un componente que dure más que el tirador, a revisar en el paso 9).
- ✅ Paso 8: `IDamageable`, `HealthComponent` (envuelve `Core.Health`; `HealthChanged(current, max)` y `Died`
  una sola vez), `DeactivateOnDeath` y prefab `Dummy`. `Projectile` busca con `other.GetComponentInParent`
  y expira con cualquier impacto. Capas `Player` (6), `Enemy` (7) y `PlayerProjectile` (8); la matriz
  desactiva PlayerProjectile×Player y PlayerProjectile×PlayerProjectile. Vistos: conversión implícita
  `Object`→`bool`, interfaces sin `==` de Unity ni serialización, campos nuevos en assets existentes
  (toman el inicializador de C#), overrides de componentes añadidos, recrear una instancia pierde sus overrides.
- Siguiente: **paso 9**, enemigos que persiguen y oleadas (`WaveSpawner` con `WaveMath`, pool de enemigos
  que viva fuera de quien dispara).

Mantén esta sección al día cuando se complete un paso.
