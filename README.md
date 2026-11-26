/Recursos: tileset, pds y escenario en resolución original

# Escenario 2D Pixel Art — Ciudad Cyberpunk Nocturna

Escenario original en **pixel art** para un videojuego 2D de scroll lateral desarrollado e integrado en **Unity 6 (URP 2D)**. El proyecto plantea un recorrido urbano nocturno con estética **cyberpunk / synthwave**, organizado por planos de profundidad, elementos decorativos integrados, puntos de referencia claros y un personaje jugable como escala.

---

## Sobre la actividad

El proyecto responde al diseño y montaje de un escenario 2D jugable en pixel art cumpliendo los siguientes objetivos:

- **Temática libre** estructurada en planos diferenciados (cielo/fondo lejano, fondo intermedio y terreno jugable).
- **Elementos decorativos** integrados de forma coherente en el entorno (mínimo cinco).
- **Recorrido legible** con punto de inicio y final reconocibles, variaciones de altura y un punto de interés intermedio.
- **Silueta de personaje** como referencia visual de escala y elemento jugable.
- **Coherencia técnica y artística**: misma escala de píxel, perspectiva lateral consistente y dirección/paleta de iluminación unificada sin deformaciones.

---

## Diseño visual y capas del escenario

La ambientación elegida es una **ciudad futurista al anochecer**, combinando un cielo degradado en tonos índigo, magenta y naranja cálido con arquitectura urbana oscura e iluminación de neón (cian, magenta, verde y ámbar).

Todos los sprites se encuentran en `Assets/Art/` y están dispuestos en la escena `Assets/Scenes/SampleScene.unity` según su orden de renderizado (`Sorting Order`), del plano más lejano al más cercano:

| Orden | Capa / Plano | Archivo | Resolución | Descripción |
| :---: | :--- | :--- | :---: | :--- |
| `0` | Cielo lejano | `07_Lejano.png` | 512 × 288 px | Cielo nocturno degradado con luna pixelada, estrellas y nubes magenta sobre horizonte anaranjado. |
| `1` | Horizonte lejano | `06_Fondo_Lejano.png` | 512 × 284 px | *Skyline* de rascacielos morados con ventanas encendidas y una gran torre de telecomunicaciones. |
| `2` | Fondo intermedio | `05_Fondo_Intermedio.png` | 512 × 255 px | Edificios urbanos a media distancia con escaleras de incendios, depósitos de agua, antenas y luces. |
| `3` | Terreno jugable | `04_Terreno_Jugable.png` | 512 × 176 px | Recorrido escalonado con descenso inicial en ladrillo y acero, calle central asfaltada y ascenso hacia una plataforma elevada con bordes de neón cian y magenta. |
| `4` | Decoración | `03_Decoracion.png` | 357 × 124 px | Conjunto de mobiliario urbano y detalles ambientales distribuidos a lo largo del nivel. |
| `5` | Puntos clave del recorrido | `02_Principio_Fin.png` | 502 × 156 px | Marcadores visuales de inicio, punto de interés central y meta del recorrido. |
| `6` | Personaje / Referencia de escala | `01_Personaje.png` | 11 × 26 px | Silueta oscura del protagonista con brillo de contorno verde neón y cian, usada como personaje controlable y referencia de proporción. |

### Elementos decorativos (`03_Decoracion.png`)

El entorno incorpora **siete** elementos decorativos integrados en la estética urbana futurista (superando el mínimo de cinco):

1. **Antena parabólica** orientada hacia el horizonte en la zona alta izquierda.
2. **Contenedores de basura metálicos** situados tanto en el descenso izquierdo como en la calle inferior.
3. **Barrera de obra** a rayas con luz roja de advertencia.
4. **Máquina expendedora iluminada** con panel de luces neón multicolores.
5. **Postes eléctricos con cableado aéreo** cruzando el espacio sobre la calle central.
6. **Chimenea / respiradero industrial** emitiendo columnas de vapor.
7. **Cartel publicitario holográfico** con iluminación morada y cian junto a la zona superior derecha.

### Recorrido: Inicio, Punto de Interés y Final (`02_Principio_Fin.png`)

El diseño del terreno guía al jugador de izquierda a derecha a través de tres hitos visuales bien diferenciados:

- **Inicio (izquierda):** cabina / terminal de acceso iluminada con una flecha verde de neón que señaliza el punto de partida.
- **Punto de interés (zona central baja):** puesto callejero de ramen nocturno con toldo a rayas y un letrero luminoso cálido, aprovechando la parte más baja del recorrido como zona de descanso visual.
- **Final (derecha):** vehículo volador futurista suspendido con haz de luz magenta junto a una señal luminosa sobre la plataforma más alta.

---

## Implementación en Unity

### Controles y movimiento del personaje

El control del jugador está implementado en [`Assets/Script/PlayerController.cs`](Assets/Script/PlayerController.cs) y asociado al objeto `01_Personaje_0` dentro de `SampleScene.unity`.

- **Desplazamiento horizontal:** teclas `A` / `D` o flechas `←` / `→` (`Input.GetAxisRaw("Horizontal")`) con velocidad configurable (`speed = 5f`). El sprite se voltea automáticamente según la dirección del avance (`sr.flipX = move < 0`).
- **Salto:** tecla `Espacio` (`Input.GetButtonDown("Jump")`) con impulso vertical `jumpSpeed = 12.4f`.
- **Física 2D estilo arcade:** se configura el `Rigidbody2D` en `Awake()` con `gravityScale = 3f` para un salto ágil, rotación bloqueada (`freezeRotation = true`), interpolación activada (`Interpolate`) y un `PhysicsMaterial2D` con `friction = 0f` para evitar que el personaje se quede enganchado al rozar paredes o escalones.
- **Detección de suelo:** mediante `OnCollisionStay2D`, se comprueba la normal de contacto (`p.normal.y > 0.5f`) para permitir saltar únicamente cuando el personaje apoya sobre una superficie horizontal.
- **Compatibilidad con Unity 6:** el script utiliza directivas de preprocesador para soportar tanto la API moderna `rb.linearVelocity` como `rb.velocity` en versiones anteriores:

```csharp
#if UNITY_6000_0_OR_NEWER
    Vector2 Vel { get => rb.linearVelocity; set => rb.linearVelocity = value; }
#else
    Vector2 Vel { get => rb.velocity; set => rb.velocity = value; }
#endif
```

```csharp
void FixedUpdate()
{
    Vel = new Vector2(move * speed, Vel.y);
    if (jump && grounded) Vel = new Vector2(Vel.x, jumpSpeed);
    jump = false;
    grounded = false;
}
```

### Colisiones, límites y cámara

- **Terreno jugable (`04_Terreno_Jugable_0 (1)`):** utiliza un `PolygonCollider2D` ajustado al perfil exacto de los escalones, la calle central y las plataformas elevadas.
- **Personaje (`01_Personaje_0`):** combina `BoxCollider2D`, `Rigidbody2D` y `PlayerController`.
- **Límites del escenario (`07_Lejano_0`):** incorpora un `PolygonCollider2D` perimetral que delimita los bordes laterales y superior para impedir que el jugador salga del área visible.
- **Renderizado y cámara:** la escena emplea **Universal Render Pipeline (URP) 2D** con una `Global Light 2D` y una `Main Camera` ortográfica (`orthographic size = 5`) encuadrada sobre el escenario completo.

---

## Estructura del repositorio

```text
Escenario-Videojuego/
├── Assets/
│   ├── Art/
│   │   ├── 01_Personaje.png           # Silueta del personaje / referencia de escala
│   │   ├── 02_Principio_Fin.png       # Inicio, puesto de comida (POI) y vehículo final
│   │   ├── 03_Decoracion.png          # Elementos decorativos urbanos
│   │   ├── 04_Terreno_Jugable.png     # Plataformas y suelo jugable escalonado
│   │   ├── 05_Fondo_Intermedio.png    # Edificios a media distancia
│   │   ├── 06_Fondo_Lejano.png        # Skyline lejano y torre de comunicaciones
│   │   └── 07_Lejano.png              # Cielo nocturno synthwave con luna y nubes
│   ├── Scenes/
│   │   └── SampleScene.unity          # Escena principal jugable
│   ├── Script/
│   │   └── PlayerController.cs        # Control de movimiento, salto y física 2D
│   └── Settings/                      # Configuración de URP 2D, iluminación e Input Actions
├── Packages/
│   ├── manifest.json                  # Dependencias de Unity (URP 2D, Sprite, Tilemap, etc.)
│   └── packages-lock.json
├── ProjectSettings/                   # Ajustes del motor, física 2D e Input Handling
├── .gitignore
└── README.md
```

---

## Requisitos

| Herramienta | Versión recomendada | Uso |
| :--- | :--- | :--- |
| **Unity Hub** | Última versión estable | Instalar el editor y gestionar el proyecto |
| **Unity Editor** | `6000.6.10f1` (Unity 6) | Abrir, probar y compilar el proyecto |
| **Git** | Cualquier versión reciente | Clonar el repositorio |

> No es obligatorio instalar Visual Studio ni Rider si únicamente vas a abrir y probar el escenario desde Unity.

---

## Instalación y ejecución

### 1. Instalar Unity Hub y Unity Editor

1. Descarga e instala **Unity Hub** desde [unity.com/download](https://unity.com/download).
2. En **Installs → Install Editor**, instala la versión **`6000.6.10f1`** (o una versión compatible de Unity 6).
3. Si deseas generar un ejecutable, añade el módulo **Windows Build Support** durante la instalación.

### 2. Clonar o descargar el repositorio

**Con Git (recomendado):**

```bash
git clone https://github.com/adribarrera/Escenario-Videojuego.git
```

**O mediante ZIP:** descarga el repositorio desde GitHub (**Code → Download ZIP**) y descomprímelo en una ruta local sin caracteres especiales.

> Comprueba que en la carpeta raíz aparecen `Assets/`, `Packages/`, `ProjectSettings/` y `.gitignore`. Carpetas como `Library/` o `Logs/` no forman parte del repositorio y Unity las genera automáticamente al abrir el proyecto.

### 3. Abrir el proyecto en Unity Hub

1. Abre **Unity Hub** y ve a la pestaña **Projects**.
2. Pulsa **Add → Add project from disk** y selecciona la carpeta `Escenario-Videojuego`.
3. Haz clic sobre el proyecto para abrirlo. La primera apertura tardará unos minutos mientras Unity importa los sprites y descarga los paquetes definidos en `Packages/manifest.json` (requiere conexión a internet).

### 4. Probar la escena

1. En el panel **Project**, abre `Assets/Scenes/SampleScene.unity`.
2. Pulsa el botón **▶ Play** en la parte superior del editor.
3. Haz clic dentro de la vista **Game** para darle el foco al teclado y prueba el recorrido:
   - **`A` / `D`** o **`←` / `→`**: mover al personaje.
   - **`Espacio`**: saltar entre los distintos escalones y plataformas.

---

## Solución de problemas frecuentes

| Problema | Causa habitual | Solución |
| :--- | :--- | :--- |
| **Los controles no responden al pulsar Play** | `Active Input Handling` configurado solo en el sistema nuevo (`Input System Package`) | Aunque el proyecto ya viene configurado en `Both`, si Unity lo cambia ve a **Edit → Project Settings → Player → Other Settings → Active Input Handling**, selecciona **Both** y reinicia el editor. |
| **Los sprites se ven borrosos o suavizados** | Filtro de textura en modo `Bilinear` o compresión activa | Selecciona las imágenes en `Assets/Art/`, cambia en el Inspector **Filter Mode** a **`Point (no filter)`** y **Compression** a **`None`**, y pulsa **Apply**. |
| **Aviso de versión distinta de Unity** | Editor instalado diferente a `6000.6.10f1` | Instala la versión `6000.6.10f1` desde Unity Hub o abre el proyecto bajo una versión compatible de Unity 6. |
| **Errores al descargar paquetes 2D / URP** | Sin conexión a internet en la primera apertura | Conéctate a internet y vuelve a abrir el proyecto para que el Package Manager resuelva `Packages/manifest.json`. |
| **El personaje atraviesa o se atasca en el terreno** | Colisionador desactualizado en el objeto del suelo | Selecciona `04_Terreno_Jugable_0 (1)` en la jerarquía y revisa su componente `PolygonCollider2D` en el Inspector. |
