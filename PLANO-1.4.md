# Plan: Xerife Dock con el aspecto completo de macOS (1.4 → 1.6)

Lo que **ya existe** y no se incluye aquí: Centro de control, Spotlight + Preguntar, Launchpad, Mission Control, escritorios,
Stage Manager, pilas, widgets en el escritorio, notificaciones al estilo Mac + Concentración + actividades en directo, salvapantallas,
Vista rápida, historial del portapapeles, acoplamiento de ventanas, esquinas activas, cursores e iconos al estilo Mac,
24 temas de fondos de pantalla (claro/oscuro) con el puente según el horario y el nuevo efecto Genio (1.3).

Leyenda: ✅ hecho · 🔧 en curso · ⏳ en cola · ⚠️ limitado por Windows · ❌ imposible

## Lote 1 · Ajustes del sistema (1.4)
- ✅ La ventana de configuración se convierte en **«Ajustes del sistema»**: búsqueda en la parte superior, tarjeta de cuenta (foto y nombre del usuario de Windows)
  y barra lateral con **iconos de colores en cuadrados**, agrupados como en Mac.
- ✅ Nuevas páginas con controles reales:
  - **Wi-Fi** (lista de redes, conexión, activar/desactivar), **Bluetooth**, **Red** (IP, VPN → Windows).
  - **Sonido** (volumen, salida, sonidos de alerta), **Pantallas** (brillo, luz nocturna, escala → Windows).
  - **Batería/Energía** (nivel, modo de energía, ahorro).
  - **General** (Acerca de este equipo con especificaciones al estilo de «Acerca de este Mac», Almacenamiento con barra de colores,
    Aplicaciones de inicio, Fecha y hora e Idioma).
  - **Privacidad y seguridad**, **Usuarios**, **Teclado**, **Ratón/Panel táctil**, **Impresoras** (accesos a Windows).
- ✅ Menú del logotipo: «Acerca de este equipo» abre una ventana propia al estilo Mac; «Ajustes del sistema…» abre la nueva ventana.

## Lote 2 · Barra de menús y notificaciones (1.4)
- ✅ Menús **reales** de la aplicación activa (menús Win32; las aplicaciones sin menú clásico usan los menús genéricos actuales).
- ✅ Iconos de la bandeja de Windows en la barra (ya existían: botón ⌃).
- ✅ Centro de notificaciones **con widgets** debajo del calendario (tiempo, batería y recordatorios del día).
- ✅ Notificaciones agrupadas por aplicación, con «Borrar todo» (ya existía).

## Lote 3 · Atajos ⌘ y gestos (1.5)
- ✅ Modo «Alt = ⌘» (opcional, en Atajos y esquinas): ⌘Q, ⌘W, ⌘H (ocultar), ⌘M (minimizar), ⌘, (ajustes de la aplicación), ⌘Espacio (Spotlight).
- ✅ **⌘Tab** con selector de aplicaciones al estilo Mac (iconos grandes sobre cristal).
- ✅ **Capturas ⌘⇧3 / ⌘⇧4 / ⌘⇧5** con miniatura flotante en la esquina (arrastrar, editar y eliminar).
- 🔧 Gestos en paneles táctiles de precisión: 3 dedos ↑ Mission Control, ↓ App Exposé, ← → cambiar de escritorio (Raw Input; falta probar los gestos). ⚠️ Los gestos de Windows deben estar configurados como «Nada».

## Lote 4 · Aplicaciones del sistema (1.5)
- ✅ **Monitor de actividad** (CPU, memoria, disco y red; cerrar procesos).
- ✅ **Elementos recientes** en el menú del logotipo (aplicaciones y documentos).
- ✅ **Compartir** (Uso compartido en proximidad de Windows) desde las miniaturas de capturas, los archivos de las pilas y el menú de las pilas del Dock.
- ✅ **Finder** ligero (Favoritos, Ubicaciones, Etiquetas, vistas de Iconos/Lista/Columnas/Galería, búsqueda y Vista rápida): barra lateral de favoritos, etiquetas de colores y vistas de columnas y galería.

## Lote 5 · Apariencia, fondos y animaciones (1.6)
- Fondos de pantalla:
  - ✅ **8 nuevos minimalistas** (Degradado suave, Dunas mínimas, Esfera, Curvas de nivel, Horizonte tranquilo, Cristal esmerilado, Arcos y Tono único).
  - ✅ **10 nuevos vívidos** (Cristal líquido, Ondas 3D, Neón suave, Gotas de color, Colinas en capas, Formas flotantes, Degradado de malla, Papel plegado, Atardecer en franjas y Oscuro OLED), y mejoras de brillo y grano en los 12 originales.
  - 🔧 **6 paisajes** generados localmente con IA y ampliados a 4K; a la espera de las imágenes en `assets/paisagens`.
  - ✅ **Fondos dinámicos** para todos los temas: «Dinámico (sigue el sol)» pasa gradualmente de claro a oscuro al amanecer y al atardecer.
  - ✅ **Salvapantallas animado**: 3 vídeos tranquilos (Aurora, Lava suave, Océano) o un MP4 propio; al volver, el fotograma se convierte en el fondo. ⚠️ En Windows 11 reciente no se muestra el vídeo detrás de los iconos (solo en pruebas, `XDOCK_VIDEO_MESA=1`).
  - ✅ Alternar cada hora/día. ✅ Fondo por escritorio y monitor. ✅ Fotos de la carpeta del usuario (cambio cada hora/día). ✅ El color de acento sigue el fondo.
  - ✅ **8 nuevos fondos de colores** (Ondas de color, Pétalos, Cintas, Aurora, Burbujas, Prisma, Montañas de colores y Remolino): diseños originales inspirados en Mac, tabletas y móviles.
- Apariencia:
  - ✅ Tamaño de los iconos de la barra lateral de Finder, mayor contraste, reducción de transparencia (según Windows) y color de acento por aplicación.
  - ✅ Fuente oficial Inter 4.1 integrada en el `.exe` (`assets/fonts`, licencia en `OFL.txt`). ✅ Sonidos del sistema al estilo Xerife (originales; los sonidos anteriores se restauran al cerrar o desinstalar).
  - ✅ (mediante el salvapantallas) Pantalla de bloqueo al estilo Mac (reloj grande sobre el fondo; la contraseña sigue siendo la de Windows). ⚠️
  - ⚠️ Indicadores tipo semáforo rojo/amarillo/verde sobre las ventanas de otras aplicaciones (experimental y desactivado de forma predeterminada).
- Animaciones:
  - ✅ El icono «salta» al abrirse (ya existía). ✅ La ventana aparece desde el icono al abrir una aplicación desde el Dock.
  - ✅ Efecto muelle (spring) en Launchpad, carpetas, paneles y selector de aplicaciones.
  - ✅ Cambio de escritorio con deslizamiento (animación propia de Windows, mediante gestos y Mission Control), enlazando ahora los movimientos sin tirones; «Mostrar escritorio» aparta las ventanas.
  - ✅ Efecto «Sugar» como tercera opción de minimización.
- Rendimiento:
  - ✅ Caché de fondos (en disco y miniaturas en memoria). ✅ El «Modo ligero» desactiva el cristal y las animaciones.
  - ✅ Los iconos nuevos se cargan en segundo plano; cuando el PC está inactivo, se ralentizan los temporizadores internos.

## Lote 6 · Finder, pilas y widgets
- ✅ Finder: pestañas (Ctrl+T, Ctrl+W, clic central), copiar/cortar/pegar y arrastrar con barra de progreso, renombrar en el sitio (F2), Nueva carpeta, Recientes y Carpetas inteligentes.
- ✅ Pilas en abanico, cuadrícula o lista (como en Mac), ordenar por fecha/nombre/tipo y arrastrar archivos fuera.
- ✅ Nuevos widgets: Reloj digital, Agenda (con aviso 5 minutos antes) y Notas.

## Limitaciones de Windows
❌ Siri · iCloud · Handoff/Continuidad con iPhone · AirDrop con dispositivos Apple · App Store · cambiar el inicio de sesión real de Windows ·
sonidos, fuentes y fondos originales de Apple (por derechos de autor, todos los diseños de este proyecto son originales).

Leyenda adicional: 🔧 = escrito y compilado; falta probarlo en pantalla.

## Antes de distribuir
- 🔧 Volver a generar el paquete 4K (56 temas = 112 fondos) cuando estén los paisajes; los 3 vídeos ya están en `Papeis de Parede (4K)`.
- ✅ Fuente oficial Inter (rsms/inter 4.1, licencia OFL) en `assets/fonts`, con `OFL.txt`.

## Reglas
- Primero, probar todo en `bin\teste` (junto a la versión instalada). Solo distribuir cuando se haya aprobado la actualización.
- No incluir créditos de Claude en los commits ni en el proyecto.
