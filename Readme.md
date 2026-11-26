# Informe de práctica: Juego del coche con AR Foundation

**Asignatura:** Ingeniería y Tecnología
**Herramientas:** Unity, AR Foundation, C#, dispositivo móvil Android
**Fecha:** 26 de noviembre de 2026

---

## 1. Objetivo

Adaptar el juego del coche del Codelab de AR Foundation para añadir una mecánica de puntuación:

- Cuando el coche toca un **paquete**, suma **1 punto** y aparece otro paquete.
- Cuando el coche toca una **araña**, resta **1 punto** y aparece otra araña.
- La **puntuación se muestra en pantalla**.

La araña se configura igual que el paquete: un prefab con collider en modo trigger y un spawner que la coloca al azar sobre el plano bloqueado. Lo nuevo es el tag del coche y la lógica de puntos.

## 2. Punto de partida

El Codelab proporciona la detección de planos, el retículo que indica dónde colocar el juego, el bloqueo de un plano de conducción (`DrivingSurfaceManager`), el coche y el generador de paquetes (`PackageSpawner`).

## 3. Desarrollo

### 3.1. Retículo (`ReticleBehaviour`)

El retículo se posiciona en el plano que está en el centro de la pantalla. Para ello:

1. Se calcula el centro de la pantalla con `Camera.main.ViewportToScreenPoint`.
2. Se lanza un raycast con `ARRaycastManager` contra `TrackableType.PlaneWithinBounds`.
3. Se prioriza el plano bloqueado y, si no existe, se usa el primer impacto.
4. Se mueve el retículo al punto de impacto y se muestra u oculta el hijo visual según haya plano.

Se sustituyó `hits.Length` por `hits.Count` (porque `hits` es una `List`) y `SingleOrDefault` por un bucle `foreach`, ya que `ARRaycastHit` es un `struct` y `SingleOrDefault` nunca devuelve `null`.

### 3.2. Sistema de puntuación (`ScoreManager`)

Se creó un objeto vacío `ScoreManager` con un script que sigue el patrón *singleton* para poder acceder a él desde cualquier otro script:

```csharp
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    public TMP_Text ScoreText;
    private int score = 0;

    private void Awake() { Instance = this; UpdateText(); }

    public void AddPoints(int amount)
    {
        score += amount;
        UpdateText();
    }

    private void UpdateText()
    {
        if (ScoreText != null) ScoreText.text = "Puntos: " + score;
    }
}
```

El texto se muestra con un componente **Text - TextMeshPro** de la interfaz.

### 3.3. Paquete (`PackageBehaviour`)

Se añadió `OnTriggerEnter`: si el objeto que entra en el trigger tiene el tag `Car`, se suma un punto y se destruye el paquete. Al quedar `Package == null` en el spawner, este genera uno nuevo en el siguiente `Update()`.

```csharp
private void OnTriggerEnter(Collider other)
{
    if (collected || !other.CompareTag("Car")) return;
    collected = true;
    ScoreManager.Instance.AddPoints(1);
    Destroy(gameObject);
}
```

### 3.4. Araña (`SpiderBehaviour` y `SpiderSpawner`)

La araña funciona igual que el paquete, pero resta un punto:

```csharp
ScoreManager.Instance.AddPoints(-1);
Destroy(gameObject);
```

El `SpiderSpawner` reutiliza el método estático `PackageSpawner.FindRandomLocation`, que elige un triángulo aleatorio de la malla del plano bloqueado y un punto aleatorio dentro de él.

### 3.5. Evitar que la araña aparezca sobre el paquete

Se añadió una distancia mínima configurable (`MinDistanceFromPackage`, 0,5 m por defecto). El spawner prueba hasta `MaxAttempts` (20) posiciones aleatorias y elige la primera cuya distancia en el plano al paquete sea suficiente. La distancia se calcula solo con los ejes X y Z, ignorando la altura. Si el plano es demasiado pequeño y no se encuentra sitio, se usa la última posición probada.

### 3.6. Configuración en Unity

| Elemento | Configuración |
|---|---|
| Coche | Tag `Car` en el objeto con el collider y `Rigidbody` |
| Prefab del paquete | Collider con **Is Trigger** activado y script `PackageBehaviour` |
| Prefab de la araña | Modelo del Asset Store (*Fuga Spiders*), escala reducida, collider con **Is Trigger** y script `SpiderBehaviour` |
| `SpiderSpawner` | Referencias a `DrivingSurfaceManager`, `PackageSpawner` y prefab de la araña |
| `ScoreManager` | Referencia al texto TextMeshPro de la UI |

## 4. Problemas encontrados y soluciones

| Problema | Causa | Solución |
|---|---|---|
| `NullReferenceException` en el retículo | Referencias sin asignar o componentes ausentes | Añadir comprobaciones con `Debug.LogError` para localizar cuál fallaba |
| `RaycastManager is null` | `DrivingSurfaceManager` no obtenía el `ARRaycastManager` | Añadir `[RequireComponent]` y asignarlo con `GetComponent` en `Awake` |
| `Child no asignado` | Campo `Child` vacío en el Inspector | Arrastrar el hijo visual del retículo al campo |
| Araña sobre el paquete | Posición aleatoria sin restricciones | Distancia mínima con reintentos en `SpiderSpawner` |

## 5. Resultado

El juego detecta un plano, permite bloquearlo y colocar el coche sobre él. Sobre el plano aparecen un paquete y una araña en posiciones aleatorias y separadas entre sí. Al tocar el paquete la puntuación sube un punto, y al tocar la araña baja un punto. En ambos casos el objeto desaparece y se genera uno nuevo. La puntuación se actualiza en pantalla en tiempo real.

## 6. Conclusiones

- El sistema de **triggers** de Unity permite detectar colisiones de forma sencilla, siempre que uno de los objetos tenga `Rigidbody` y el tag esté en el objeto que contiene el collider.
- El patrón **singleton** simplifica la comunicación entre los objetos del juego y el marcador.
- Reutilizar la lógica del `PackageSpawner` evita duplicar código y facilita añadir nuevos tipos de objetos.
- Gran parte de los errores en AR vienen de referencias sin asignar en el Inspector, por lo que conviene validarlas con mensajes de depuración.

## 7. Posibles mejoras

- Evitar también que un paquete nuevo aparezca sobre una araña existente.
- Añadir sonidos y efectos visuales al recoger paquetes o tocar arañas.
- Mostrar una pantalla de fin de partida o un temporizador.

---

## 8. Captura del juego

![Captura del juego funcionando](media/captura.png)

*Figura 1. Juego del coche en realidad aumentada con paquete, araña y puntuación en pantalla.*