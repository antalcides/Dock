<p align="center">
  <img src="docs/imagens/logo.png" width="128" alt="Logotipo de Xerife Dock">
</p>

<h1 align="center">Xerife Dock</h1>

<p align="center">
  <b>Dale a Windows 10 y 11 el aspecto de los Mac actuales.</b><br>
  Dock, barra superior, Launchpad, Spotlight, Centro de control, notificaciones, widgets y mucho más, todo en español y gratis.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/versi%C3%B3n-1.4.1-0A84FF?style=for-the-badge" alt="Versión 1.4.1">
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-2B2B2B?style=for-the-badge&logo=windows" alt="Windows 10 y 11">
  <img src="https://img.shields.io/badge/idioma-es--ES-34C759?style=for-the-badge" alt="Español">
  <img src="https://img.shields.io/badge/precio-gratis-FF9500?style=for-the-badge" alt="Gratis">
</p>

<p align="center">
  <a href="../../releases/latest/download/XerifeDock-Instalador.exe"><b>⬇ Descargar el instalador</b></a> &nbsp;·&nbsp;
  <a href="../../releases/latest/download/XerifeDock-Portatil.zip"><b>⬇ Descargar la versión portátil</b></a> &nbsp;·&nbsp;
  <a href="https://www.youtube.com/@xerifetech">▶ Canal de Xerife Tech</a>
</p>

![Escritorio con Xerife Dock: barra superior transparente, widgets, notificaciones y el Dock](docs/imagens/01-area-de-trabalho.png)

---

## Índice
- [Qué es](#qué-es)
- [Descarga e instalación](#descarga-e-instalación)
- [Recorrido visual](#recorrido-visual)
- [Funciones](#funciones)
- [Atajos](#atajos)
- [Cómo está construido](#cómo-está-construido)
- [Compilar desde el código](#compilar-desde-el-código)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Seguridad y privacidad](#seguridad-y-privacidad)
- [Preguntas frecuentes](#preguntas-frecuentes)
- [Licencia y créditos](#licencia-y-créditos)

---

## Qué es

**Xerife Dock** es una aplicación para Windows que lleva la experiencia de macOS (Sequoia y Tahoe) a tu PC, sin cambiar el sistema ni modificar archivos de Windows:

- un **Dock** real, con ampliación al pasar el cursor, animación de salto al abrir una aplicación y efecto **genio** al minimizar;
- una **barra superior** transparente que reacciona al fondo de pantalla y a las ventanas;
- **Launchpad**, **Spotlight**, **Mission Control**, **Centro de control** y **Centro de notificaciones**;
- **widgets** en el escritorio, **Stage Manager**, escritorios virtuales y **salvapantallas** con un reloj grande;
- **56 temas de fondos de pantalla** originales (claros y oscuros, con cambios según el sol), **salvapantallas animado**, **cursor negro** e **iconos** dibujados al estilo Mac.

Todo está creado desde cero: no se han usado iconos, imágenes ni código de Apple.

---

## Descarga e instalación

| | Archivo | Descripción |
|---|---|---|
| 🧩 **Instalador** | [`XerifeDock-Instalador.exe`](../../releases/latest/download/XerifeDock-Instalador.exe) | Se instala solo para tu cuenta (sin pedir permisos de administrador), crea un acceso directo y permite **iniciar con Windows**. |
| 📦 **Portátil** | [`XerifeDock-Portatil.zip`](../../releases/latest/download/XerifeDock-Portatil.zip) | Descomprime el archivo en cualquier carpeta o memoria USB y abre `XerifeDock.exe`. Los ajustes se guardan en la carpeta `datos`. |

**Ambas versiones incluyen todo lo necesario**:
- **112 fondos de pantalla 4K** (56 temas, claros y oscuros) y 3 vídeos para el salvapantallas animado;
- el **instalador oficial de .NET Framework 4.8** de Microsoft, que solo se usa en versiones antiguas de Windows 10 que aún no incluyen este componente.

No necesitas descargar nada más.

**Requisitos:** Windows 10 (versión 1809 o posterior para todas las funciones) o Windows 11, de 32 o 64 bits.

> **Aviso de SmartScreen:** como la aplicación no tiene una firma digital de pago, Windows puede mostrar «Windows protegió tu PC». Haz clic en **Más información › Ejecutar de todas formas**.

**Primera ejecución:** aparecerá la pantalla de bienvenida para elegir:
- si se inicia con Windows;
- si se oculta la barra de tareas;
- si se muestra la barra superior;
- la posición del Dock;
- el tema.

Después podrás cambiarlo todo desde **clic derecho en el Dock › Ajustes de Xerife Dock**.

---

## Recorrido visual

### Barra superior, widgets y notificaciones
La barra superior es **transparente** sobre el fondo de pantalla y adapta el texto (blanco o negro) a la imagen. Cuando una ventana está maximizada, se convierte en cristal.

Las notificaciones aparecen en **banners de cristal** en la esquina superior derecha. Los widgets permanecen en el escritorio, detrás de las ventanas.

![Widgets del tiempo, reloj, calendario y sistema](docs/imagens/13-widgets.png)

### Centro de notificaciones
Haz clic en el reloj para abrirlo. Las notificaciones se agrupan por aplicación y el calendario aparece debajo.

Aquí también aparecen las notificaciones de otras aplicaciones: WhatsApp, correo electrónico, Discord y Windows.

![Centro de notificaciones](docs/imagens/02-central-de-notificacoes.png)

### Centro de control
Incluye:
- Wi-Fi con una lista de redes;
- Bluetooth con interruptor real;
- Concentración, modo oscuro, captura y grabación de pantalla, duplicación de pantalla, luz nocturna, teléfono y temporizador;
- brillo, volumen y el módulo «Reproduciendo».

Puedes elegir qué controles aparecen y en qué orden.

![Centro de control](docs/imagens/03-central-de-controle.png)

### Launchpad
Todas las aplicaciones instaladas, en páginas deslizables, con búsqueda, carpetas y organización mediante arrastrar y soltar. También puedes verlas **por categorías**, como en «Apps» de macOS Tahoe.

![Launchpad con todas las aplicaciones](docs/imagens/04-launchpad.png)
![Launchpad por categorías](docs/imagens/07-launchpad-categorias.png)

### Spotlight (Alt+Espacio)
Busca aplicaciones y archivos, calcula, convierte unidades y ejecuta **acciones rápidas**. Incluye filtros (Ctrl+1 a 5) y comandos breves, por ejemplo:
- `ms` silencia el sonido;
- `np` activa No molestar;
- `timer 5 min` inicia un temporizador.

![Spotlight con acciones rápidas](docs/imagens/08-spotlight-acoes.png)
![Spotlight con un temporizador](docs/imagens/09-spotlight-temporizador.png)

### Mission Control y escritorios (Alt+F3)
Muestra todas las ventanas en tiempo real. En la parte superior aparecen los **escritorios virtuales** de Windows:
- haz clic en un escritorio para cambiar;
- «+» crea un escritorio nuevo;
- haz clic derecho para cerrar el actual.

![Mission Control con los escritorios virtuales](docs/imagens/06-mission-control.png)

### Menú del escritorio
Haz clic derecho en un espacio vacío del escritorio para abrir un menú al estilo del Finder, con opciones para crear una carpeta, pegar, cambiar el fondo, abrir widgets, cambiar la vista y abrir Terminal.

Mayús + clic derecho sigue abriendo el menú original de Windows.

![Menú contextual del escritorio](docs/imagens/05-menu-da-area-de-trabalho.png)

### Estilos de icono (macOS Tahoe)
Predeterminado, oscuro, transparente o tintado con el color de acento. Se aplica al Dock, Launchpad, Spotlight y las notificaciones.

![Los cuatro estilos de icono](docs/imagens/11-estilos-de-icone.png)

### Salvapantallas
Fondo desenfocado con fecha y un reloj grande, como la pantalla de bloqueo de Mac. No se activa mientras se reproduce vídeo o música.

![Salvapantallas con reloj grande](docs/imagens/12-protetor-de-tela.png)

### Ajustes
Todo está organizado en páginas inspiradas en los Ajustes del sistema de macOS.

| | |
|---|---|
| ![Apariencia](docs/imagens/10-config-1.png) | ![Notificaciones y concentración](docs/imagens/10-config-2.png) |
| ![Centro de control](docs/imagens/10-config-3.png) | ![Barra superior](docs/imagens/10-config-4.png) |
| ![Escritorio](docs/imagens/10-config-5.png) | ![Ventanas](docs/imagens/10-config-6.png) |

---

## Funciones

<details open>
<summary><b>Dock</b></summary>

- **Ampliación al pasar el cursor:** el icono bajo el cursor permanece fijo y el Dock se expande a los lados, a 60 fps.
- **Clic:** abre la aplicación, trae su ventana al frente o la minimiza con el efecto **genio** (o de escala).
- **Clic sostenido:** vista previa en directo de las ventanas de la aplicación.
- **Botón central:** abre una ventana nueva de la aplicación.
- **Indicadores:** punto para las aplicaciones abiertas, salto al abrir y punto rojo cuando una aplicación requiere atención.
- **Arrastrar:**
  - permite reorganizar los iconos;
  - arrastrar un icono fuera del Dock lo quita;
  - soltar una carpeta crea un **grupo** (Descargas ya viene configurada);
  - soltar un archivo **sobre una aplicación** lo abre con ella;
  - soltarlo en la **Papelera** lo envía a la Papelera.
- **Aplicaciones recientes:** las tres últimas aplicaciones cerradas aparecen junto a las abiertas.
- **Grupos con color y símbolo:** clic derecho › Color de la carpeta (8 colores) y Añadir símbolo (emoji o letras).
- **Ocultación automática** cuando una ventana cubre el Dock. Se oculta durante los juegos y vídeos a pantalla completa.
- **Posición:** abajo, a la izquierda o a la derecha.
- **Varios monitores:** el Dock se mueve a la pantalla cuyo borde toca el cursor.
- **Papelera** llena o vacía, con sonido al vaciarla.
</details>

<details>
<summary><b>Barra superior</b></summary>

- **Fondo:** transparente (reacciona al fondo de pantalla y a las ventanas maximizadas), cristal o sólido.
- **Menú del sistema:** Acerca de, Ajustes, Forzar salida, Suspender, Reiniciar, Apagar y Bloquear.
- **Nombre de la aplicación activa** y menús Archivo, Editar, Ver, Ventana y Ayuda, que envían los atajos correspondientes.
- **Menú Ventana:** mitades, cuartos, maximizar, centrar y Mission Control.
- **Elementos personalizables:** actividades en directo, bandeja de Windows (⌃), búsqueda, Reproduciendo, Concentración, Wi-Fi, batería (con gráfico) y sonido.
- **Actividades en directo:** temporizador, cronómetro y descargas en curso.
- **Una barra por monitor.**
</details>

<details>
<summary><b>Notificaciones y concentración</b></summary>

- **Banners** de cristal apilados: haz clic para abrirlos, arrástralos para descartarlos y ajusta cuánto tiempo aparecen.
- **Notificaciones de otras aplicaciones:** se leen del Centro de notificaciones de Windows. Al borrarlas en el Dock también se borran en Windows.
- **Notificaciones del Dock:** temporizador, descarga completada y batería baja.
- **Modos de concentración:** No molestar, Trabajo, Juego, Descanso y Personal. Al activar la concentración:
  - las notificaciones van directamente al Centro, sin banner;
  - también puedes silenciar las notificaciones de Windows;
  - puedes cargar el perfil con el mismo nombre.
</details>

<details>
<summary><b>Launchpad, Spotlight y Mission Control</b></summary>

- **Launchpad:**
  - páginas con navegación mediante arrastre, rueda del ratón y flechas;
  - búsqueda mientras escribes;
  - carpetas, incluso las que se crean soltando una aplicación sobre otra;
  - reorganización, vista por categorías y desinstalación.
- **Spotlight:**
  - busca de aplicaciones y archivos (índice de búsqueda de Windows);
  - calculadora y conversiones («10 km a mi», «30 c a f»);
  - acciones rápidas, filtros y temporizador;
  - historial del portapapeles (Alt+V), guardado solo en memoria.
- **Mission Control:** todas las ventanas en directo y los escritorios virtuales en la parte superior.
- **Vista rápida:** pulsa Espacio sobre un archivo seleccionado en el Explorador para ver una vista previa.
</details>

<details>
<summary><b>Escritorio y ventanas</b></summary>

- **Widgets:** reloj analógico, calendario, sistema (procesador, memoria, batería o disco) y tiempo. El tiempo se obtiene del servicio gratuito Open-Meteo.
- **Stage Manager:** las ventanas inactivas aparecen como miniaturas en directo en un lateral.
- **Acoplamiento al arrastrar (Sequoia):**
  - lleva la ventana a un borde (mitad), una esquina (cuarto) o la parte superior (maximizar);
  - una vista previa de cristal muestra dónde quedará;
  - también puedes usar Ctrl+Alt+flechas.
- **Esquinas activas:** cada esquina puede abrir Launchpad, Mission Control, Spotlight, Notificaciones o el salvapantallas, mostrar el escritorio o bloquear la pantalla.
- **Salvapantallas** con un reloj grande.
- **Menú contextual** al estilo del Finder.
</details>

<details>
<summary><b>Apariencia</b></summary>

- **Tema:** automático, claro u oscuro.
- **Cristal:** líquido (macOS reciente) o clásico, con **8 colores de acento**.
- **Iconos dibujados al estilo Mac:**
  - Archivos, Ajustes, Calculadora, Notas, Terminal, Fotos, Cámara, Mail, Paint, Música, Grabadora, Mapas, Tiempo y Captura;
  - **Calendario y Reloj dinámicos**, que muestran el día y la hora.
- **Estilos de icono:** predeterminado, oscuro, transparente y tintado.
- **Iconos al estilo Mac para las carpetas de Windows:** Documentos, Descargas, Imágenes, Música, Vídeos, Papelera y Este equipo. Puedes restaurar los iconos anteriores.
- **56 temas de fondos de pantalla originales**, cada uno en versión clara y oscura. El tema puede seguir la apariencia de Windows o el ciclo solar; también puedes usar tus fotos.
- **Cursor negro al estilo Mac** (opcional).
- **Efectos de sonido** discretos.
- **Modo ligero** para equipos modestos.
</details>

<details>
<summary><b>Sistema</b></summary>

- **Escala automática** para 1080p, 1440p, 4K, 8K, ultrapanorámico (21:9 y 32:9) y cualquier escala de Windows.
- **Atajos personalizables.**
- **Perfiles de configuración**, por ejemplo, «Trabajo» y «Juegos».
- **Exportación e importación** de ajustes.
- **Barra de tareas de Windows** oculta (opcional), con la bandeja accesible desde ⌃.
- **Inicio con Windows.**
- **Vigilante de seguridad:** si el Dock se cierra inesperadamente, restaura la barra de tareas y los ajustes de Windows.
- **Bajo consumo:** alrededor del 0,1 % de CPU en reposo y memoria devuelta a Windows cuando el Dock está inactivo.
</details>

---

## Atajos

| Atajo | Acción |
|---|---|
| **Alt+Espacio** | Spotlight |
| **Alt+F1** | Launchpad |
| **Alt+F3** | Mission Control |
| **Alt+V** | Historial del portapapeles |
| **Ctrl+Alt+← / →** | Acoplar la ventana en la mitad izquierda o derecha |
| **Ctrl+Alt+↑ / ↓** | Maximizar / centrar |
| **Espacio** (en el Explorador) | Vista rápida |
| **Ctrl+Q** (opcional) | Cerrar la aplicación activa, como Cmd+Q |

Los cuatro primeros atajos se pueden cambiar en **Ajustes › Atajos y esquinas**.

**Argumentos de línea de comandos:**
- `--sair`, `--config`, `--launchpad`, `--spotlight`, `--mission`;
- `--notificacoes`, `--central`, `--protetor`, `--area-transferencia`, `--bandeja`;
- `--icones-usuario on|off`, `--desinstalar`.

---

## Cómo está construido

Xerife Dock es una aplicación **C# 5 + WPF** basada en **.NET Framework 4.8**, incluido en Windows 10/11. Por eso el archivo `.exe` ocupa menos de 1 MB y se inicia en aproximadamente un segundo.

Se compila con `csc.exe`, incluido en Windows, sin Visual Studio ni SDK.

### Componentes principales

| Parte | Como funciona |
|---|---|
| **Dock** | Ventana WPF transparente que solo dibuja los iconos. El fondo de cristal es una ventana independiente, en su propio hilo, con el desenfoque nativo de Windows (`SetWindowCompositionAttribute`) y las esquinas mediante `SetWindowRgn`. Así, cambiar el tamaño del cristal nunca bloquea la animación. |
| **Animación a 60 fps** | Un ciclo en `CompositionTarget.Rendering` con suavizado exponencial basado en el tiempo, activo solo mientras hay movimiento. Cada fotograma tarda unos 0,15 ms. |
| **Efecto genio** | Miniaturas en directo de DWM (`DwmRegisterThumbnail`) divididas en 28 franjas y deformadas en forma de embudo. Se ejecuta en un hilo dedicado y sincronizado con `DwmFlush`. La animación de minimización de Windows solo se desactiva durante la sesión. |
| **Aplicaciones abiertas** | `EnumWindows` y el AppUserModelID de cada ventana (`SHGetPropertyStoreForWindow`), igual que la barra de tareas. Iconos de 256 px mediante `IShellItemImageFactory`. |
| **Iconos al estilo Mac** | Recorte en superelipse (el «squircle» de Apple), sombra suave y caché en disco. Los iconos propios se dibujan mediante `DrawingVisual`. Los estilos oscuro, transparente y tintado son filtros por píxel. |
| **Reserva de espacio** | `SHAppBarMessage` (AppBar), el mismo mecanismo que usa la barra de tareas, evita que las ventanas maximizadas queden detrás del Dock o la barra. |
| **Barra superior reactiva** | Mide el brillo medio del fondo que hay detrás (`StretchBlt` en modo HALFTONE) para elegir texto blanco o negro y detectar ventanas en contacto con ella. |
| **Notificaciones** | `UserNotificationListener` (WinRT) lee el Centro de notificaciones de Windows. Los banners son ventanas WPF que no roban el foco. |
| **Reproduciendo** | `GlobalSystemMediaTransportControlsSessionManager` (WinRT), con carátula, pausa y cambio de pista. |
| **Bluetooth** | `Windows.Devices.Radios` (WinRT). |
| **Acoplamiento al arrastrar** | `SetWinEventHook` (inicio y fin del movimiento de una ventana) y vista previa animada. El acoplamiento nativo de Windows solo se desactiva durante la sesión (`SPI_SETDOCKMOVING`). |
| **Menú del escritorio** | Gancho de ratón de bajo nivel. Solo intercepta el clic derecho en un espacio vacío (`LVM_HITTEST` en la lista de iconos del Explorador). |
| **Spotlight** | Índice de búsqueda de Windows mediante OLE DB (`Search.CollatorDSO`), `DataTable.Compute` para cálculos y conversiones propias. |
| **Fondos de pantalla** | Dibujados por código: degradados de baja resolución con desenfoque, ampliación, brillo y grano. Se exportan en 4K. |
| **Cursor** | Archivos `.cur` generados en varios tamaños y aplicados mediante el registro y `SPI_SETCURSORS`, con copia del cursor original. |
| **Seguridad** | Un proceso vigilante (`--vigia`) espera a que se cierre el Dock. Si algún ajuste quedó modificado (barra de tareas, animación, acoplamiento o notificaciones de Windows), lo restaura. |

Las integraciones con Windows 10/11 usan los metadatos `.winmd` incluidos en `C:\Windows\System32\WinMetadata`. En versiones antiguas de Windows, esas funciones se desactivan.

---

## Compilar desde el código

1. Descarga o clona este repositorio.
2. Coloca el instalador sin conexión de .NET Framework 4.8 en `redist\NDP48-x86-x64-AllOS-ENU.exe`. No se incluye en el repositorio porque es un archivo de Microsoft de 115 MB; descárgalo desde <https://go.microsoft.com/fwlink/?linkid=2088631>.
3. Ejecuta `compilar.bat`.

En `bin\` se generan estos tres archivos:
- `XerifeDock.exe`, la aplicación;
- `XerifeDock-Instalador.exe`, que incluye la aplicación, los fondos de pantalla y .NET 4.8;
- `XerifeDock-Portatil.zip`.

`compilar-net8.bat` genera una versión alternativa en .NET 8 que requiere el SDK.

Los fondos de pantalla de la carpeta `Papeis de Parede (4K)` se pueden volver a generar con:

```
bin\XerifeDock.exe --gerar-papeis "Papeis de Parede (4K)" 3840 2160
```

---

## Estructura del proyecto

```
Xerife Dock/
├─ src/                    código de la aplicación (~11 600 líneas, 36 archivos)
│  ├─ App.cs               inicio, instancia única, línea de comandos y requisitos
│  ├─ Dock.cs              Dock: diseño, animación, ocultación, menús y grupos
│  ├─ GlassWindow.cs       cristal del Dock en un hilo propio
│  ├─ WindowFx.cs          efectos genio y escala al minimizar y restaurar
│  ├─ MenuBar.cs           barra superior reactiva, menús y actividades
│  ├─ ControlCenter.cs     Centro de control personalizable
│  ├─ Avisos.cs            notificaciones, banners, concentración y temporizadores
│  ├─ Launchpad.cs         Launchpad: páginas, carpetas, organización y categorías
│  ├─ AppCatalog.cs        aplicaciones instaladas, carpetas y categorías
│  ├─ Spotlight.cs         Spotlight, acciones rápidas y portapapeles
│  ├─ Expose.cs            Mission Control y escritorios virtuales
│  ├─ Stage.cs             Stage Manager y escritorios virtuales
│  ├─ Widgets.cs           widgets de escritorio y del tiempo
│  ├─ Janelas.cs           acoplamiento, salvapantallas y menú del escritorio
│  ├─ Pastas.cs            estilos de icono, carpetas de color e iconos de Windows
│  ├─ IconStyle.cs         iconos con forma squircle y caché
│  ├─ DrawnIcons.cs        iconos dibujados por código
│  ├─ Wallpapers*.cs, Vividos.cs, Paisagens.cs   fondos de pantalla
│  ├─ Cursors.cs           cursor negro al estilo Mac
│  ├─ Midia.cs             reproducción multimedia y efectos de sonido
│  ├─ SettingsWindow.cs    ventana de ajustes
│  ├─ Shell.cs             ventanas, AppBar, barra de tareas y ajustes
│  ├─ Native.cs            llamadas a Windows (Win32, DWM)
│  └─ …                    temas, atajos, seguridad y utilidades
├─ setup/Instalador.cs     instalador WPF con .NET 4.8 y fondos incluidos
├─ assets/                 icono de la aplicación
├─ Papeis de Parede (4K)/  112 fondos (56 temas × claro/oscuro) y 3 vídeos
├─ docs/imagens/           imágenes de esta página
├─ compilar.bat            compila con csc.exe de Windows
├─ LEIA-ME.md              manual en español
└─ LICENCA.txt             licencia de uso
```

## Seguridad y privacidad

- **Sin permisos de administrador:** funciona sin ellos. La única excepción opcional es cambiar los iconos de todas las carpetas de Windows.
- **Sin cuenta ni seguimiento:** no solicita una cuenta ni envía datos. La única conexión es la del widget del tiempo (solo envía el nombre de la ciudad a Open-Meteo) cuando está activado. El comprobador de actualizaciones también se conecta, pero solo si configuras un enlace.
- **Portapapeles:** el historial se guarda **solo en memoria** e ignora el contenido que los gestores de contraseñas marcan como confidencial.
- **Todo es reversible:** la barra de tareas, el cursor, el fondo de pantalla, los iconos de carpeta, el acoplamiento y las notificaciones se restauran al desactivar la opción o cerrar el Dock.
- **Código abierto** en este repositorio para que cualquiera pueda revisarlo.

## Preguntas frecuentes

**¿Funciona en Windows 10?**
Sí. En Windows 10, los paneles usan un fondo sólido en lugar del cristal de Windows 11. «Reproduciendo» y las notificaciones de otras aplicaciones requieren Windows 10 versión 1809 o posterior.

**¿Consume muchos recursos?**
No. En reposo usa alrededor del 0,1 % del procesador. En equipos modestos, activa el **Modo ligero**.

**¿Y durante los juegos?**
El Dock y la barra se ocultan automáticamente al jugar a pantalla completa.

**¿Cómo se desinstala?**
- Versión instalada: Ajustes de Windows › Aplicaciones instaladas › Xerife Dock.
- Versión portátil: cierra la aplicación desde el menú del Dock y elimina la carpeta.

**¿Es de Apple?**
No. Es un proyecto independiente; consulta la licencia a continuación.

## Licencia y créditos

**Gratis y no se puede vender.** Puedes usarlo y compartirlo sin modificar los archivos, siempre que conserves los créditos. Consulta [`LICENCA.txt`](LICENCA.txt).

Xerife Dock **no está afiliado a Apple Inc.** «macOS», «Mac», «Launchpad», «Spotlight», «Mission Control» y «Quick Look» son marcas comerciales de Apple Inc., mencionadas únicamente para describir el estilo. Los iconos, fondos de pantalla y elementos visuales son creaciones originales.

<p align="center">
  <img src="docs/imagens/logo.png" width="48" alt=""><br>
  <b>Creado por Xerife Tech</b><br>
  <a href="https://www.youtube.com/@xerifetech">youtube.com/@xerifetech</a>
</p>
