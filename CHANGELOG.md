## 1.9.106 — 02/12/2026 (Solo Dock: el estado son íconos del Dock)
- Versión 1.9.106. En Solo Dock, el estado ya no va en una franja aparte: son íconos del Dock, al final, con la misma ampliación al pasar el mouse, rebote y animación que las apps: botón de McBar (abre Preferencias), íconos de la bandeja de Windows, batería (abre el Centro de control), Centro de control y reloj (abre widgets).
- Los íconos de la bandeja de Windows se actualizan cuando cambia la bandeja. Clic izquierdo y clic derecho se mandan a la app dueña, y el menú se ancla al ícono del Dock.
- Volumen y Wi-Fi no están en Solo Dock: se manejan desde el Centro de control.
- Limitaciones de esta versión: el ícono del reloj y el del botón de McBar son glifos de Segoe MDL2 (hay que revisar que se vean bien); el botón de McBar abre Preferencias, no el menú completo. Los ítems de estado no se pueden quitar ni reordenar.
- Barra de menú e isla no cambian.

## 1.9.105 — 02/12/2026 (Solo Dock: menús hacia arriba y sin volumen ni Wi-Fi)
- Versión 1.9.105. En Solo Dock, volumen y Wi-Fi no tienen botón en la barra: se manejan desde el Centro de control.
- En Solo Dock, los menús de la bandeja, la batería y el botón de McBar se abren hacia arriba (la barra está abajo). Antes se abrían hacia abajo y Windows los empujaba fuera de la pantalla.
- Pendiente: que los indicadores se comporten como íconos del Dock (ampliación al pasar el mouse, rebote y animación como las apps) y que los íconos de la bandeja de Windows también. Es un cambio del modelo de ítems del Dock; no está hecho en esta versión.

## 1.9.104 — 02/12/2026 (corte del bucle con el Explorador)
- Versión 1.9.104. El log del 1.9.102 mostró que McBar se pisaba sola: el vigilante corregía el borde superior con aviso al escritorio, el Explorador volvía a cambiar el área de trabajo, y la corrección se repetía cada pocos segundos. Ventanas maximizadas quedaban detrás de la barra y después se bajaban.
- La corrección del vigilante ahora va sin aviso (como el resto de sus correcciones).
- Mientras McBar avisa al escritorio (5 s), McBar ignora los avisos de área de trabajo que le llegan: son los suyos.
- Sin cambios visuales. Solo cambia el comportamiento de la reserva.

## 1.9.103 — 02/12/2026 (modo Solo Dock)
- Versión 1.9.103. Nueva opción "Solo Dock" en Preferencias → Barra superior → Tipo. En ese modo no hay barra de menú ni isla: el Dock ocupa todo el ancho abajo y el estado (botón de McBar, bandeja, clima, batería, red, volumen, Centro de control y reloj) va en su extremo derecho.
- El grupo de menús de la app activa no se muestra en Solo Dock (cada app muestra sus menús).
- Barra de menú e isla no cambian. Solo Dock no es el predeterminado.
- Limitación de esta versión: el estado queda pegado al extremo derecho del Dock, pero no tiene fondo propio. Si los íconos llegan a tapar el estado con muchas apps abiertas, hay que revisarlo a mano.
- Pruebas: `SoloDockTests` (modo, valor por defecto e isla).

## 1.9.102 — 02/12/2026 (vuelta a la reserva manual del monitor principal)
- Versión 1.9.102. La barra del monitor principal vuelve a la reserva manual de McBar (su AppBar propia + `WorkArea`, con el reacomodo de íconos y maximizadas de siempre). La prueba de ManagedShell (1.9.95 a 1.9.101) no reservaba el borde de forma estable: el área de trabajo quedaba en 0 a los 3 segundos y el Explorador la deshacía. El camino de ManagedShell queda como opción experimental apagada.
- Ajustes: `PrimaryManagedBar` queda apagado por defecto y una migración (look 4) lo apaga también en los ajustes guardados durante la prueba de 1.9.96.
- Pruebas: el test de 1.9.96 pasa a comprobar el ajuste apagado, y hay un test nuevo de la migración.
- Sin cambios visuales.

## 1.9.101 — 02/12/2026 (guarda de la reserva de ManagedShell)
- Versión 1.9.101. El área de trabajo ya no puede pisar el lugar de arriba del monitor principal mientras la barra de ManagedShell está visible: WorkArea deja de escribir ese rectángulo y lo registra en el log (con quién lo pidió). Al devolver la pantalla completa sí se escribe. Sin cambios visuales.

## 1.9.100 — 02/12/2026 (vuelta atrás de la reacomodación al crear la barra)
- Versión 1.9.100. Al crear la barra de ManagedShell ya no se re-maximizan las ventanas: en el log de 1.9.99 el área de trabajo quedó en 0 y no en 28. La reacomodación queda solo al devolver la pantalla completa.

## 1.9.99 — 01/12/2026
- Versión 1.9.99. Las ventanas maximizadas se restauran y se vuelven a maximizar al cambiar la barra, para recalcular el área (antes un SW_MAXIMIZE solo podía quedar sin efecto).

## 1.9.98 — 01/12/2026
- Versión 1.9.98. Mismo contenido que 1.9.97, más el arreglo de abajo.
- Ventanas maximizadas: al crear o quitar la barra de ManagedShell se vuelven a maximizar, para que ocupen el área nueva (debajo de la barra, o toda la pantalla).

## 1.9.97 — 01/12/2026
- Versión 1.9.97. Se subió el número porque 1.9.96 ya se había entregado con otro contenido; con el mismo número el instalador no aparece.
- Incluye todo lo de 1.9.96 (ver abajo).

## 1.9.96 — 01/12/2026
- Foco 1.9.96: al activar una ventana desde el Dock se verifica que quedó al frente; si no, se reintenta con SwitchToThisWindow. Evita que el siguiente toque minimice la app equivocada.
- Dock 1.9.96: tocar el ícono de una app que ya está al frente la minimiza (como macOS). Solo minimiza la ventana del frente. Está encendido por defecto; se puede apagar en Preferencias → Dock.
- Corrección 1.9.96: al pasar de barra a isla, las ventanas no volvían a ocupar toda la pantalla. Ahora, al quitar la barra de ManagedShell, el área de trabajo se restablece 2 s después.
- Efecto genio quitado por completo (motor, cálculos y pruebas). Minimizar, restaurar y arrastrar a la papelera usan la animación normal de Windows.
- Diagnóstico 1.9.96: 3 s después de crear la barra de ManagedShell, el log registra el alto del área de trabajo (debe ser 28).
- Corrección 1.9.96: al cambiar a isla, la barra de ManagedShell seguía visible. Ahora se oculta y se cierra en pasos separados, y se registra en el log si algo falla.
- Versión 1.9.96. **Prueba:** una migración (LookVersion 3) enciende `PrimaryManagedBar` una vez en los ajustes guardados.  `PrimaryManagedBar` viene encendido por defecto en esta versión. Antes de publicar hay que volver a `false` y cambiar la prueba `Ajuste_PrimaryManagedBar_EstaEncendidoEnLaPruebaDe1_9_96`.
- El número nuevo hace que el instalador se muestre al actualizar: con 1.9.95 McBar relanzaba la copia instalada y no se veía la versión nueva.
- Incluye la línea de registro de la barra ManagedShell y la corrección de compilación de AppBarEdge (ver 1.9.95).

## 1.9.95 — 01/12/2026 (etapa 12 en prueba: AppBar de ManagedShell en el monitor principal)
- **Nuevo ajuste `PrimaryManagedBar`, apagado por defecto.** Si se activa, la barra de menú del monitor principal se registra como AppBar de ManagedShell (la librería que probamos en el prototipo ShellProto, que sí reserva el borde superior en Windows 11). Los demás monitores siguen igual.
- Con el flag activo, el monitor principal sale del reparto manual del área de trabajo (`WorkArea`): lo reserva ManagedShell.
- Sin cambios visuales: mismos colores, textos y posición. Sin pantalla nueva en Preferencias.
- Limitación: con el flag activo, la barra del principal no se oculta en pantalla completa (la lógica de `SetFullscreen` no se trasladó todavía).
- Pendiente: monitores secundarios con ManagedShell (próxima etapa), y quitar el código manual cuando el principal esté probado.
- Paquete `ManagedShell` 0.0.374 en el proyecto.
- Corrección de compilación (log de build de la primera subida): `AppBarEdge.Top` chocaba con la propiedad heredada `AppBarEdge` de `AppBarWindow`. Ahora se escribe con su namespace completo.
- Registro nuevo: la barra de ManagedShell escribe una línea en el log al crearse. Sirve para saber si el ajuste `PrimaryManagedBar` está activo en una prueba.
- Versión 1.9.95.
## 1.9.94 — 30/11/2026 (páginas en la píldora de la isla)
- **Notch quitado.** Sus páginas pasan a la píldora de la isla: la rueda del mouse sobre la píldora alterna entre **Ahora** (la hora de siempre) y **Oración** (p. ej. "Dhuhr 13:30"). Con música sonando, la píldora sigue mostrando la música. El clic no cambia.
- Textos nuevos (delegados): "Sin ubicación" (sin ciudad del clima), "Sin datos" (la consulta de horarios falló), "Fin del día" (ya pasaron todos los horarios).
- Los horarios se piden a Aladhan una vez por día. Si fallan, se reintenta cada 5 minutos.
- `Panels/NotchWindow.cs` quedó vacío a propósito (ver TrayUia.cs).
- Versión 1.9.94.
## 1.9.93 — 30/11/2026 (corta el bucle de íconos del escritorio)
- Los íconos del escritorio ya no se bajan cada ~10 s. El log mostraba "2 bajados 26 px" sin parar: el Explorador los volvía a subir y McBar los bajaba de nuevo. Ahora se acomodan solo después de un cambio del área de trabajo.
- Limitación que sigue: mientras el área de trabajo no reserve la barra de arriba, los íconos pueden quedar debajo de ella. Eso se resuelve con la etapa 12 (ManagedShell).
- Versión 1.9.93.
## 1.9.92 — 30/11/2026 (menos repintado al acomodar el área de trabajo)
- `WorkArea.Verify`: una corrección que no es de la barra de arriba ya no avisa a todas las ventanas ni reacomoda las maximizadas. Antes cada corrección repintaba todo el escritorio.
- Parcial: los íconos del escritorio y las ventanas maximizadas siguen sin respetar la barra de arriba en Windows 11. La solución de fondo es la etapa 12 (ManagedShell).
- Versión 1.9.92.
## 1.9.91 — 30/11/2026 (menú ordenado, ícono de bandeja quitado)
- **Ícono de McBar en la bandeja: quitado.** Sus opciones pasaron al menú del botón de McBar: Bandeja, Letras, Notch, Apps de la bandeja e Iniciar con Windows. `Native/McBarTrayIcon.cs` quedó vacío a propósito.
- **Apps de la bandeja** vive ahora en `Native/TrayMenu.cs`.
- **Preferencias agrupada** en cinco bloques separados por líneas, en el mismo orden lógico que el menú del botón: General · Barra de menú, Isla dinámica y Dock · Launchpad, Esquinas activas, Teclado, Notificaciones, Widgets y Bandeja · Estilo Mac y Personalización · Instalación y Diagnóstico.
- Ningún texto cambió. Siguen pendientes de aprobación: "Apps de la bandeja", "(corriendo)" y "(cerrada)".
- Versión 1.9.91.
## 1.9.90 — 30/11/2026 (papelera con ventana, notch)
- **Ventana arrastrada a la papelera (etapa 8):** si se suelta la ventana activa sobre la papelera del Dock, después de moverla al menos 24 px, se minimiza dentro de la papelera con el efecto genio. Minimiza, no cierra. Los escritorios, las barras y las ventanas maximizadas no cuentan.
- **Notch (etapa 9):** píldora centrada bajo la barra, con tres páginas: Ahora (hora y fecha), Música (la canción que suena o "Sin música") y Oración (próximo horario o "Sin horarios de oración"). Un clic pasa a la página siguiente. Se abre desde el menú del ícono, ítem "Notch".
- Textos nuevos (aprobados por delegación): "Notch", "Ahora", "Música", "Oración", "Sin música", "Sin horarios de oración", "Próximo".
- Bandeja por UI Automation (etapa 11): se deja para más adelante (ver ETAPAS).
- Pruebas en `NotchTrashTests`.
- Versión 1.9.90.
## 1.9.89 — 30/11/2026 (corrección de prueba de horarios de oración)
- `PrayerTimes.Parse`: si `data` es `null` (respuesta de error de Aladhan), devuelve lista vacía en vez de fallar. La prueba `Parse_RespuestaSinTimings_DevuelveVacio` fallaba en el build de 1.9.88.
- Versión 1.9.89.
## 1.9.88 — 30/11/2026 (vidrio reactivo conectado)
- **Vidrio reactivo (etapa 10):** con el tema Vidrio, McBar mide cada 1,5 s la franja de 32 px debajo del área de trabajo del monitor principal. Si el fondo es claro, el vidrio pasa a tinte claro (`Themes/GlassLight.xaml`, con textos del tema claro). Si es oscuro, vuelve al vidrio de siempre. Hay histéresis para que no parpadee.
- Nueva opción `GlassReactive` (por defecto encendida) en Settings. No tiene pantalla todavía.
- Solo afecta al tema Vidrio. Con los otros temas no se captura nada.
- Limitación: si Windows no reserva el área de trabajo debajo de la barra, la franja medida queda debajo de la propia barra y el vidrio no reacciona. No se pudo probar aquí.
- Versión 1.9.88.
## 1.9.87 — 30/11/2026 (vidrio reactivo: sensor, sin conectar)
- **Vidrio reactivo (etapa 10), parte 1:** `Core/GlassAdaptation.cs` mide la luminosidad de una zona (BT.709) y decide si el fondo es oscuro o claro, con histéresis entre 0,42 y 0,58 para que no parpadee. `Native/GlassSampler.cs` captura esa zona cada 1,5 s y avisa solo cuando cambia.
- **No está conectado.** Ningún elemento de pantalla cambia todavía. Conectarlo cambia cómo se ve el vidrio sobre fondos claros, así que se hace después de que lo apruebes.
- Pruebas en `GlassTests`.
- Versión 1.9.87.
## 1.9.86 — 30/11/2026 (efecto genio)
- **Efecto genio** al minimizar y restaurar (`Native/GenieEffect.cs`, matemática en `Core/GenieMath.cs`). Una miniatura en vivo de DWM se achica y se mueve hacia el centro inferior del monitor en 380 ms, con desaceleración y desvanecimiento al final. Al restaurar, hace el recorrido inverso desde ese punto.
- Lo usan `WindowOps.Minimize` (Stage Manager y "Ocultar" del Dock) y `WindowOps.Activate` (si la ventana estaba minimizada). Si no se conoce el lugar original, se restaura sin efecto.
- Limitación: el efecto achica y desplaza el rectángulo, no deforma la imagen en curva como el genio de macOS. DWM dibuja la miniatura en un rectángulo.
- `GenieEffect.Enabled` (por defecto encendido) permite apagarlo desde código.
- Pruebas de la matemática en `GenieTests`.
- Versión 1.9.86.
## 1.9.85 — 30/11/2026 (horarios de oración, datos)
- **Horarios de oración:** `Core/PrayerTimes.cs` consulta la API de Aladhan (https://aladhan.com, gratis, sin clave) con la ciudad y coordenadas del clima (Preferencias → Ciudad). Método 3 (Muslim World League). Devuelve Fajr, Sunrise, Dhuhr, Asr, Maghrib e Isha, y el próximo horario.
- Todavía no hay pantalla: los textos se aprueban antes de mostrarlos.
- `WeatherService.ResolveCityAsync` pasó a `internal` para reusar la geocodificación.
- Versión 1.9.85.
## 1.9.84 — 30/11/2026 (letras sincronizadas)
- **Letras:** se abren desde el menú del ícono de McBar (Letras). Muestran las líneas de la canción que suena y resaltan la que corresponde a la posición actual. Si no hay letra con tiempos, dicen "Sin letras para esta canción".
- Letras desde LRCLIB (https://lrclib.net, gratis, sin clave). Primero busca por título, artista y duración; si no hay coincidencia, busca por título y artista.
- Si la isla de medios está apagada, la ventana usa su propia sesión de medios y la libera al cerrarse.
- Versión 1.9.84.
## 1.9.83 — 30/11/2026 (corrección de compilación)
- `McBarTrayIcon.cs`: faltaba `using System.Windows.Controls.Primitives;` para `PlacementMode` (error CS0103 en el build de 1.9.82).
- Versión 1.9.83.

## 1.9.82 — 30/11/2026 (bandeja de archivos)
- **Bandeja de archivos:** se abre desde el menú del ícono de McBar (Bandeja). Se suelta un archivo y queda guardada su ruta (no se copia ni se mueve). Arrastrando la fila, el archivo sale hacia otra ventana. Guarda hasta 12, lo más nuevo arriba. "Vaciar bandeja" quita la lista, no borra los archivos.
- La bandeja no se cierra al perder el foco, para que no se cierre al arrastrar desde el Explorador.
- Versión 1.9.82.

## 1.9.81 — 30/11/2026 (ícono propio de McBar y lista de apps de la bandeja)
- **Ícono propio de McBar en la bandeja** (junto al reloj). Clic izquierdo o derecho abre el menú: Abrir Preferencias, Iniciar con Windows (casilla), Apps de la bandeja y Salir de McBar. Se vuelve a agregar si el Explorador se reinicia.
- **Apps de la bandeja:** el menú lista las apps que Windows recuerda como apps de bandeja (registro `NotifyIconSettings`), con si están corriendo. Si están corriendo, al tocarlas se trae su ventana principal al frente. La lectura del registro ya existía para avisar a las apps; ahora también se muestra.
- Revisión de click-through (etapa 2): sin cambios. La barra de McBar es un AppBar y no usa click-through. Lo único que lo usaba era el modo Gota, que está oculto.
- Versión 1.9.81.

## 1.9.80 — 30/11/2026 (Stage Manager con archivos, papelera dentro del Dock, Gota oculta)
- **Stage Manager, arrastrar archivos:** al sostener un archivo sobre una miniatura, la app que se trae al frente se queda en la franja mientras dura el arrastre. Ya no se minimiza la anterior ni se oculta la franja, así que al soltar el archivo dentro de esa ventana no vuelve el programa de antes. Al soltar, se registra la app anterior en la franja.
- **Papelera:** al tumbarse gira sobre su centro y se achica un poco (escala 0,74), así no baja por debajo del borde del Dock.
- **Gota:** oculta en Preferencias (opción "Gota" quitada del selector Tipo). Si quedó guardada, pasa a barra de menú. El código se conserva para retomarlo (`SettingsStore.GotaDisponible = false`).
- Test `Ajustes_LaGotaSeQuitoYPasaAIsla` reescrito como `Ajustes_LaGotaOcultaSePasaABarraDeMenu`.
- Versión 1.9.80.

## 1.9.79 — 30/11/2026 (corrección de compilación y test de la gota)
- Test `Ajustes_LaGotaSeQuitoYPasaAIsla` reemplazado por `Ajustes_LaGotaEsUnEstiloValido`: "Gota" es un estilo válido desde 1.9.77 y ya no se degrada a isla.
- `ScreenSaverWindow.Show` marcado con `new` (warning CS0108).

## 1.9.78 — 30/11/2026 (papelera que se tumba, gota que toma el tamaño del panel)
- **La papelera se puede arrastrar.** Al sacarla del Dock se tumba sobre su borde inferior derecho y abre la tapa. Al soltarla afuera, vacía la papelera y vuelve a su lugar al terminar. Si se suelta adentro del Dock, solo vuelve a su lugar, sin vaciar nada.
- **Gota:** el cuerpo que se estira toma el tamaño real de la isla o del Dock (antes era un ancho fijo de 300 px), así que el paso de gota a panel no queda cortado.
- **Corrección de versión:** `app.manifest` decía 1.9.74.0 y ahora coincide con el proyecto (1.9.78.0).
- Los archivos de documentación (`ETAPAS.md` y `PRUEBAS.md`) quedan al día con 1.9.75 a 1.9.78.

# Cambios

## 1.9.77 — 29/11/2026 (estilo Gota, rehecho)
- **"Gota" es ahora un estilo más**, al lado de "Barra de menú" e "Isla dinámica" (Preferencias → Barra superior → Tipo). El interruptor "Modo gota" de la 1.9.74 se quitó (si lo tenías prendido, se pasa solo al estilo Gota).
- Con el estilo Gota, la **isla** (arriba) y el **Dock** (abajo) quedan **escondidos**, y no reservan lugar en la pantalla.
- Al **acercar el mouse a un borde** se **forma una gota de agua** pegada a ese borde (colgando del borde de arriba, subiendo desde el de abajo), con un cuello que la une al borde; crece a medida que te acercás y sigue al cursor.
- Al **tocarla**, la gota **se estira y se convierte** en la isla (con sus opciones) o en el Dock (con sus íconos), **siempre pegada al borde**, con empalmes curvos en la unión (como un menisco). La isla y el Dock quedan sin separación del borde.
- Al **alejar el mouse**, el panel se esconde y la gota se vuelve a absorber en el borde.
- Es una base para afinar: el tamaño de la gota/panel, los colores y el rebote se ajustan con tus comentarios.

## 1.9.76 — 29/11/2026 (menús con el botón derecho)
- Posible causa del cuelgue al abrir menús con el botón derecho: para armar el menú de un ícono del Dock se le pedía el título a cada ventana de la app con GetWindowText, que le manda un mensaje a la otra app y espera; si esa app estaba ocupada o trabada (abriéndose, por ejemplo), McBar se quedaba esperando. Ahora el título se pide con un tiempo máximo de 100 ms (SendMessageTimeout). Lo mismo para la comprobación de "ventana con título" que se hace con cada ventana nueva.

## 1.9.75 — 29/11/2026 (arreglo de compilación)
- La 1.9.74 no compilaba: "App.Droplets" era público pero el tipo DropletWindow es interno (error CS0053). Ahora es interno.

## 1.9.74 — 29/11/2026 (modo gota, primera versión experimental)
- **Modo gota** (Preferencias → Dock, apagado de fábrica — es una primera versión para probar): aparecen **dos gotas líquidas** pegadas a los bordes, una arriba y una abajo. En reposo quedan quietas en el centro del borde; cuando **acercás el mouse** al borde, la gota se **corre hacia el cursor** (como un imán de agua) y **crece**. Al **tocar la gota de arriba** se muestra/oculta la isla o barra de arriba; al tocar la de **abajo**, el Dock. Mientras tanto, la barra/isla y el Dock normales quedan escondidos. Las gotas dejan pasar los clics salvo cuando el cursor está justo encima.
- Es una **base para iterar**: el "estirarse como gota de verdad" (teardrop líquido) y que la isla salga **centrada y pegada arriba** saliendo de la gota los afino en las próximas, según cómo la veas.
- **Texto de pantalla nuevo** (Preferencias → Dock): "Modo gota (experimental): gotas en los bordes que siguen el mouse; tocalas para abrir la isla arriba y el Dock abajo".

## 1.9.73 — 29/11/2026 (papelera más realista)
- La **papelera animada** ahora se ve más realista: un bote metálico con volumen (gradientes que dan la curva del cilindro, boca elíptica oscura, tapa con relieve y manija, sombra en el piso), en vez del dibujo plano anterior. Las animaciones (abrir al acercar un archivo, quedar "llena" con la tapa a medio cerrar) son las mismas.
- El interruptor que antes decía "Modo gota" pasa a llamarse **"Animación con rebote (gelatina)"**: era el rebote al expandir. El nombre "modo gota" queda para el modo de gotas que siguen el mouse (en camino).

## 1.9.72 — 29/11/2026 (papelera animada + modo gota)
- **Papelera animada** (Preferencias → Dock, activada de fábrica): la papelera ahora es un tacho dibujado por McBar. Está **cerrado** cuando está vacía; al **acercarle un archivo** (o arrastrar un ícono del Dock a la papelera) **se abre la tapa** con un rebote tipo gota; cuando tiene cosas queda **"llena"**, con la tapa a medio cerrar y un papel asomando. Se puede apagar y volver al ícono de siempre de Windows.
- **Modo gota / gelatina** (Preferencias → Dock, apagado de fábrica): la **isla**, los **paneles de la barra de arriba** y el **Dock** se expanden con un rebote elástico (squash & stretch), como una gota de agua que se estira y vuelve. La isla y los paneles entran con más rebote; los íconos del Dock usan un resorte sub-amortiguado que "rebota" al agrandarse. (No usa efectos de GPU, así que no afecta la memoria gráfica.)
- **Textos de pantalla nuevos** (Preferencias → Dock): "Papelera animada (la tapa se abre al acercar un archivo)" y "Modo gota: la isla, la barra y el Dock se expanden como gelatina".

## 1.9.71 — 29/11/2026 (fuga de recursos: los reinicios por "memoria gráfica")
- **McBar se quedaba sin memoria gráfica y se reiniciaba solo cada tanto.** En tu registro se veía que los "identificadores" (handles) subían sin parar (de ~1500 a ~2700 en hora y media) hasta que Windows no podía más. La causa: al revisar las apps de la bandeja (cada ~5 s, por cada app) se creaba un objeto del sistema que **no se liberaba**, y se iban acumulando. Ahora se libera enseguida. Con eso el consumo deja de crecer y no debería volver a reiniciarse por esto.
- Si aun así vuelve a pasar (puede ser el driver de video), queda el respaldo de **Preferencias → Diagnóstico → "Dibujar sin la placa de video"**.

## 1.9.70 — 29/11/2026 (barra de arriba: las ventanas y los íconos se acomodan solos, como en Windows)
- **Las ventanas maximizadas y los íconos del escritorio no se acomodaban al alto de la barra de arriba, o tardaban.** McBar ya registra la barra como "barra de escritorio" (AppBar) de Windows, que es la forma nativa (Windows reserva el lugar y reacomoda todo solo). Pero cuando el Explorador le borraba ese lugar, McBar lo re-fijaba **a mano** (un parche que el Explorador volvía a deshacer, de ahí la pelea y la tardanza). Ahora, al perderse el lugar, McBar **vuelve a afirmar la AppBar**: es Windows el que reserva de nuevo y acomoda ventanas e íconos al instante, igual que la barra de tareas. (La función ya existía desde la 1.9.63 pero había quedado sin conectar.)

## 1.9.69 — 29/11/2026 (isla: Negro y Grafito con algo de transparencia)
- Los estilos **Negro** y **Grafito** de la isla (Preferencias → Isla dinámica → Estilo) ahora son **translúcidos** (se nota un poco lo que hay detrás) en vez de 100% opacos, tanto en la píldora como en sus menús desplegables. Quedan oscuros y legibles, pero con algo de transparencia. (El estilo **Vidrio** sigue siendo el totalmente transparente, regulable con «Transparencia del vidrio».)

## 1.9.68 — 29/11/2026 (Stage Manager menos sensible)
- **La franja del Stage Manager se desplegaba apenas el mouse tocaba el borde izquierdo** (bastaba 1 px), así que se abría sola al ir a un ícono o algo pegado a la izquierda. Ahora hay que **quedarse un momento** en el borde (~0,45 s) para que aparezca; si solo pasás, no se abre. Arrastrando un archivo sigue apareciendo al toque (para poder soltarlo sobre una miniatura).

## 1.9.67 — 29/11/2026 (cuelgues: papelera y Preferencias)
- **Se colgaba al vaciar la papelera.** Dos causas, las dos arregladas:
  - Al abrir el menú de la papelera (clic derecho para vaciar) McBar consultaba la papelera (`SHQueryRecycleBin`) **en el hilo de la interfaz**; si la papelera era grande o estaba en un disco lento/red, eso tardaba segundos y colgaba todo. Ahora el menú usa el estado que ya se mantiene al día en segundo plano, y el ícono de la papelera tampoco se consulta en la interfaz.
  - Vaciar (`SHEmptyRecycleBin`) corría en un hilo del *pool* (MTA); es una API del shell y necesita un hilo **STA**. Ahora corre en un hilo STA dedicado, nunca en la interfaz.
- **Diagnóstico de cuelgues mucho más preciso.** Cuando la interfaz se traba, el informe ya no dice solo "tarea desconocida": ahora nombra el **paso exacto** (cada paso del vigilante, el armado de Preferencias sección por sección, etc.). Así, si algo todavía cuelga, el registro dice qué fue y se arregla directo.

## 1.9.66 — 29/11/2026 (íconos del escritorio)
- Íconos del escritorio: la revisión usaba el área de trabajo, que justo es lo que se pierde (arriba=0), y por eso creía que no había nada que bajar. Ahora usa lo que la barra debería reservar. Además se revisa cada ~10 s, no solo al arrancar.

## 1.9.65 — 29/11/2026 (avisos)
- Tocar un aviso ahora abre la app aunque no tenga ventana visible (p. ej. WhatsApp en la bandeja): sin el lector oficial de Windows, McBar busca la app por su nombre en la lista de apps instaladas (la misma del Launchpad) y la abre. Si el cartelito no trae el nombre de la app, lo deduce de otros textos del cartelito. Si no puede saber cuál es, lo anota en el registro.
- Barra de arriba: corregido el "ida y vuelta" del registro (el área de trabajo se volvía a perder cada ~2 s). Al recuperar el lugar de la barra McBar ya no avisa a Windows (avisar hacía que el Explorador la cambiara de nuevo); acomoda a mano las ventanas y los íconos.
- Íconos del escritorio: los que quedaban cortados debajo de la barra de arriba se bajan (opción en Ajustes, activada). El escritorio guarda la posición de cada ícono y no los reacomoda solo.

## 1.9.64 — 29/11/2026 (íconos del escritorio)
- Los íconos del escritorio ahora se reacomodan debajo de la barra de arriba: al fijar el área de trabajo McBar le manda el aviso a mano al escritorio (Windows no lo manda si el valor ya era el mismo), dos veces y fuera de la interfaz.
- Barra de arriba: el lugar que reserva se revisa cada ~0,7 s (antes cada pocos segundos) y se corrige enseguida si el Explorador lo borra, así las ventanas y los íconos no quedan un rato por detrás. Si el Explorador insiste, tras 6 correcciones en un minuto se espera 20 s entre una y otra.

## 1.9.63 — 29/11/2026 (barra de arriba)
- Corregido: al intentar recuperar el lugar de la barra de arriba, McBar la des-registraba y Windows rechazaba volver a registrarla ("no aceptó registrarla"), con cientos de líneas en el registro. Ahora solo se vuelve a pedir el lugar sin des-registrar, se limpia cualquier registro viejo antes de registrar, y si Windows rechaza el registro se reintenta recién a los 30 s.

## 1.9.62 — 29/11/2026 (dibujo por software)
- Nueva opción en Ajustes (Diagnóstico): "Dibujar sin la placa de video". Evita los errores de memoria de composición gráfica que dependen del driver; es más lento. Se aplica al reiniciar McBar.

## 1.9.61 — 29/11/2026 (papelera)
- Vaciar la papelera ya no traba McBar: se hace en segundo plano y, mientras dura, el Dock no la consulta (antes la interfaz se quedaba esperando a Windows).

## 1.9.60 — 29/11/2026 (Stage Manager)
- La franja del Stage Manager solo aparece al llegar con el mouse al borde izquierdo de la pantalla (antes se mostraba sola siempre que ninguna ventana la tapaba). Una vez abierta, se queda mientras el mouse esté sobre ella y se esconde al salir.
- Barra de arriba: red de seguridad cada pocos segundos. Si una ventana maximizada quedó metida debajo de la barra, McBar la baja (hasta 3 intentos por ventana, para no pelear con la app) y lo deja anotado en el registro.
- Barra de arriba: si el área de trabajo pierde el lugar de la barra (los íconos del escritorio quedaban detrás), McBar vuelve a registrar la barra y a fijar el área, como mucho una vez cada 20 s, y avisa en el registro.

## 1.9.59 — 29/11/2026 (ayudante de administrador)
- El ayudante de administrador de la bandeja queda apagado: si estaba activado se apaga una sola vez y se quita su tarea programada (Windows pide permiso una vez). Se puede volver a activar en Ajustes.

## 1.9.58 — 29/11/2026 (avisos)
- Al tocar un aviso (en la isla o en el centro de notificaciones) se abre la app que lo mandó: si ya está abierta pasa al frente y si no, se inicia (p. ej. WhatsApp).
- El cartelito de Windows ya no vuelve a aparecer unos segundos: McBar lo mantiene escondido mientras dure, también con el lector oficial de notificaciones.

## 1.9.57 — 29/11/2026 (cuelgues)
- Cuelgue tras hacer clic en un ícono de la bandeja (visto con Telegram): las llamadas al sistema que acompañan el clic (foco, permisos) ahora corren fuera de la interfaz.
- Al acomodar ventanas ajenas (ventana maximizada, mosaico) ya no se espera a que la otra app responda: si una app está ocupada abriéndose, McBar no se queda esperando.

## 1.9.56 — 27/11/2026 (barra superior)
- **Ventanas tapadas con la barra superior (en vez de la píldora):** McBar le pedía a Windows el mismo lugar una y otra vez; cada pedido hacía que Windows recalculara el área de trabajo y se perdiera el lugar del Dock, y McBar terminaba dándose por vencido y las ventanas quedaban debajo de la barra. Ahora el pedido se hace una sola vez mientras el rectángulo no cambie, y el vigilante insiste más antes de rendirse (4 pausas de 3 minutos en vez de 2).
- **Tema Vidrio:** la barra superior se veía casi blanca (el tinte blanco del Dock, pensado para el Dock). Ahora usa un tinte oscuro translúcido y el texto se lee bien.

## 1.9.55 — 27/11/2026 (actualizaciones, perfiles por monitor y buscador)
- **Aviso de versión nueva:** McBar consulta las versiones publicadas en GitHub (a los 40 s de abrir y cada 24 h) y avisa con una notificación. En Preferencias → Diagnóstico hay «Buscar actualizaciones» (abre la página de la versión) y un interruptor para apagar el aviso. No descarga ni instala nada solo. Con la edición de la Store no se usa. **Hace falta subir a mano el `build.yml` nuevo** (ver abajo), que publica cada versión como Release.
- **Perfil automático por monitores:** en Preferencias → Perfiles se elige qué perfil usar con un solo monitor y cuál con varios; al enchufar o desenchufar uno, McBar cambia solo.
- **Buscador de Preferencias:** arriba de la lista de secciones; escribí «volumen» o «bateria» (sin importar tildes) y salta a la opción.
- Pruebas nuevas para todo lo anterior.

## 1.9.54 — 26/11/2026 (diagnóstico y modo seguro)
- **Copiar diagnóstico** (Preferencias → Diagnóstico): copia un resumen con la versión, Windows, monitores (tamaño, escala y área de trabajo), ajustes clave, consumo y las últimas líneas del registro sin el ruido de la bandeja, listo para pegar en un mensaje.
- **Modo seguro:** McBar arranca solo con lo básico (Dock, barra y bandeja), sin teclas globales, esquinas activas, widgets, actividades en vivo, modo noche, estilo Mac ni íconos descargados. Se activa abriendo McBar con `--seguro`, manteniendo Mayús al abrirlo, o solo después de 3 errores en 10 minutos. Queda anotado en el registro. Para salir, reabrí McBar normalmente.

## 1.9.53 — 26/11/2026 (ventanas)
- **Barra, isla y Dock siempre arriba, sin reordenar de más:** cada ~3 s McBar las volvía a subir aunque ya estuvieran arriba de todo, lo que podía hacer parpadear ventanas "siempre visibles" o menús cercanos. Ahora solo sube la que realmente quedó tapada por otra ventana.

## 1.9.52 — 26/11/2026 (preferencias)
- **Ajustes dañados:** si el archivo de preferencias no se puede leer, McBar guarda una copia (`settings.json.danado`) antes de arrancar con los valores por defecto, así no se pierde todo lo configurado.
- **Intensidad del modo noche** con límites (0–100) como el resto de los valores, para que un archivo editado a mano no la deje fuera de rango.
- **Texto:** la opción de "Animaciones rápidas" ahora dice que es solo del Dock (la isla ya se dibuja siempre suavizada).

## 1.9.51 — 26/11/2026 (animaciones más suaves)
- **Movimientos con curva:** el humo al soltar un ícono fuera del Dock, el panel de notificaciones al salir, el deslizamiento de las capturas, el zoom al cerrar el Launchpad y el achicado de la lupa de pantalla se movían a velocidad constante (se sentían "mecánicos"). Ahora arrancan o frenan con curva, igual que el resto de McBar.

## 1.9.50 — 26/11/2026 (estabilidad: la interfaz no espera a nadie)
- **Abrir apps, carpetas y enlaces** (Dock, Launchpad, buscador, Configuración de Windows) se hace en un hilo aparte: abrir una app de la Store o algo en red que tarda ya no congela la barra, el Dock ni la isla.
- **Cambiar de escritorio virtual** desde Vista de ventanas ya no frena la interfaz (esperaba 120 ms por escritorio).
- **Permiso de administrador** (ayudante de la bandeja): el aviso de Windows ya no deja McBar esperando.
- **Control Center:** si falla la lectura del brillo ya no produce un error.

## 1.9.49 — 26/11/2026 (rendimiento y estabilidad)
- **Menos trabajo en reposo:** la revisión de ventanas maximizadas / pantalla completa (que recorre todas las ventanas abiertas) corre cada ~1,4 s en vez de cada 0,7 s. Cuando cambia la ventana con foco se sigue revisando al instante.
- **Errores repetidos:** si el mismo error se repite (un fallo en un cuadro de animación puede disparar cientos por segundo), se anotan los 3 primeros y después un resumen cada 200, para no llenar y alentar el registro.

## 1.9.48 — 26/11/2026 (cuelgues)
- **Seguridad de Windows** (clic en su ícono de la bandeja) ya no se abre desde la interfaz de McBar: en tu log ese clic dejaba la interfaz trabada 20 s y McBar se reiniciaba.
- **Vigilante más firme:** el registro ya no puede dejar esperando al vigilante y el informe del cuelgue no demora el reinicio automático.

## 1.9.47 — 26/11/2026 (memoria gráfica)
- **Sin memoria de composición.** Si Windows se queda sin memoria gráfica para las ventanas de WPF (error OutOfMemory dentro de la composición), la interfaz no se recupera sola y el error se repetía decenas de veces. Ahora se anota una sola vez y McBar se reinicia solo.

## 1.9.46 — 26/11/2026 (ventanas maximizadas)
- **Maximizada + ventana común.** Con una ventana maximizada y otra grande sin maximizar, cada cambio de foco prendía y apagaba la marca "hay una maximizada": el Dock se escondía y volvía, el área de trabajo cambiaba y la maximizada se sacudía. Ahora cuenta cualquier maximizada visible del monitor, así que el estado ya no parpadea.
- **Registro:** el aviso del ícono .icns (PNG) se escribe una sola vez.

## 1.9.45 — 26/11/2026 (pantallas chicas)
- **Isla en pantallas chicas.** Los cajones (clima, Wi-Fi, sonido, Centro de control…) ya no pueden ser más altos que la pantalla: si el contenido no entra, se desplaza con la rueda del mouse en vez de quedar cortado abajo (el clima de 7 días se cortaba en un notebook de 768 px de alto).
- **Paneles de la barra** (Wi-Fi, Bluetooth, sonido, temporizador): también se desplazan si no entran.

## 1.9.44 — 26/11/2026 (isla, buscador, Launchpad, Stage Manager y animaciones)
- **Isla: bordes.** La isla se dibuja siempre con transparencia por píxel (suavizada); la "ventana rápida" la recortaba con una región de Windows, que no suaviza, y los bordes se veían dentados. Además el contenido se recorta con la misma curva de la píldora.
- **Isla: botón del menú de McBar.** Queda siempre a la izquierda, con o sin app abierta (antes saltaba a la derecha cuando no había apps).
- **Wi-Fi cortado.** En la isla, el cajón se vuelve a medir cuando aparece la lista de redes (llega unos segundos después de abrirlo). En la barra, el panel era 6 px más angosto que su contenido.
- **Volumen.** El ícono cambia al de silencio (con la X) cuando el volumen llega a 0 y vuelve al normal al subir a 1 % o más; se actualiza al instante, también con cambios hechos fuera de McBar. El umbral anterior dejaba el 1 % con el ícono de silencio.
- **Isla y buscador.** Con el Launchpad o el buscador abiertos la isla se pliega y no se despliega. La lupa de la isla la pliega y le da el foco al buscador. En el Launchpad el cuadro de búsqueda queda siempre debajo de la isla.
- **Activación de la isla.** Espera 420 ms (antes 170) y hay que quedarse quieto: si el mouse sigue moviéndose, la espera se reinicia.
- **Stage Manager.** Arrastrando un archivo, la franja aparece al acercarse a menos de 48 px del borde izquierdo aunque una ventana la tape; la miniatura se agranda y se ilumina, y su ventana viene al frente a los 380 ms (antes 500).
- **Animaciones.** El tamaño de los íconos del Dock usa un resorte amortiguado (arranca y frena suave, sin tirón); la isla y los paneles rebotan menos y duran un poco más.
- **Launchpad: grilla.** Preferencias → Launchpad: tamaño de los íconos, de la letra, columnas y filas (0 = automático). Los íconos nunca se agrandan más de lo que entra en pantalla.

## 1.9.43
- Bandeja: tras un clic izquierdo, si la app (MagnAir, Ultimaker Cura…) tiene una ventana normal visible que no quedó al frente, McBar la trae al frente. El registro anota qué ventanas tenía la app y si quedó al frente, para diagnosticar los casos sin ventana visible.

## 1.9.42 — 25/11/2026 (bandeja: clic en apps de versión 3, aviso por el ayudante y diagnóstico)
- **MagnAir (y toda app que registra su ícono con versión 3) no reaccionaba al clic.** Desde la versión 3 el Shell manda, además del clic clásico, `NIN_SELECT` (izquierdo) y `WM_CONTEXTMENU` (derecho), todavía con el formato viejo de parámetros; solo la versión 4 cambia el formato. McBar mandaba esos dos mensajes únicamente desde la versión 4, así que MagnAir recibía solo `WM_LBUTTONUP`/`WM_RBUTTONUP`, como se veía en el registro (`ver=3 ... msgs=[0x202]`). Ahora la versión 3 también los recibe.
- **NVIDIA: el aviso `TaskbarCreated` ahora también sale por el ayudante de administrador.** Si Windows rechaza el aviso por permisos (error 5, la app corre con más privilegios), McBar se lo pide al ayudante (si está activado), que sí puede mandárselo. Además, si no se puede leer la ruta del programa (otro usuario o sistema), se busca por el nombre del proceso.
- **Diagnóstico en `mcbar.log`:** una línea "Bandeja (diagnóstico)" con cuántas apps de bandeja recuerda Windows, cuáles están corriendo sin ícono en McBar y cuáles no están corriendo. Con eso se ve por qué falta un ícono (por ejemplo NVIDIA).
- El vigilante de 100 ms de la 1.9.41 manda la barra de Windows al fondo como mucho una vez cada 2 s (en el registro hubo dos cuelgues de la interfaz con la 1.9.41; si vuelve a pasar, avisá).

## 1.9.41 — 25/11/2026 (arreglo del build + bandeja: íconos que faltaban, método de ManagedShell)
- **El build fallaba** (`Taskbar.ShowParked`, `HideParked`, `TrayIcon.UiaName`, `UiaElement`, `FromUia` no existen). `Native/TrayUia.cs` y `tests/McBar.Tests/Stage27Tests.cs` (de la lectura por UI Automation, 1.9.34–1.9.37) seguían en el repo porque subir mc.zip no borra archivos. Ahora vienen vacíos: se pisan al descomprimir y dejan de compilar el código viejo.
- **Íconos de la bandeja que no aparecían (NVIDIA, Seguridad de Windows…) en Windows 11.** Se comparó con ManagedShell (la librería de Cairo y RetroBar). Dos diferencias:
  - **Orden de ventanas.** ManagedShell vigila cada 100 ms que su `Shell_TrayWnd` sea la primera que encuentra Windows y manda la barra real al fondo; McBar revisaba cada 700 ms desde la interfaz. Todo ícono que se registraba en ese hueco iba al Explorador y McBar nunca lo veía. Ahora hay un vigilante de 100 ms en el hilo de la bandeja y, si McBar escondió la barra de Windows, esa barra se manda al fondo.
  - **Apps que no se re-registran.** En Windows 11 22H2 o posterior la bandeja del Explorador es XAML, así que ni ManagedShell ni McBar pueden leer lo que ya está puesto: hay que lograr que cada app se vuelva a registrar. El aviso `TaskbarCreated` de difusión no llega a las ventanas "solo de mensajes", que son las que usan muchos programas de bandeja. Ahora McBar toma de `HKCU\Control Panel\NotifyIconSettings` la lista de apps de bandeja que Windows recuerda y, de las que están corriendo y todavía no tienen ícono en McBar, manda `TaskbarCreated` directo a todas sus ventanas (incluidas las de solo mensajes). Se repite en olas (arranque, +1,5 s, +3,5 s con difusión, +8 s) y cada ~5 s, con tope de 8 intentos por programa. Queda en `mcbar.log` ("aviso TaskbarCreated directo a …").
- La ventana de la bandeja ahora se crea como la de ManagedShell (estilos de recorte y un hijo `TrayNotifyWnd`).
- Si NVIDIA o Defender siguen sin aparecer, mandá `mcbar.log`: ahí se ve si el aviso salió y a qué ventanas.

## 1.9.40 — 25/11/2026 (se quita por completo la lectura por UI Automation)
- **Se elimina la lectura de la bandeja por UI Automation (1.9.34 a 1.9.37).** El registro mostró que no encontraba ningún ícono de app y que, en cada lectura, mostraba y escondía la barra de Windows: el Explorador cambiaba el área de trabajo, McBar la corregía una y otra vez, la interfaz llegó a trabarse 6 segundos en `DockWindow.ApplyGeometry` y el menú de McBar quedaba inaccesible. Se borran el lector, el "estacionar la barra", el ajuste "Experimental…" y los campos que usaba.
- Se mantiene lo útil: al importar un ícono de la bandeja se le manda directo el aviso "se creó una barra nueva" (1.9.39), y el clic izquierdo en Seguridad de Windows abre la app (1.9.38).

## 1.9.39 — 25/11/2026 (íconos importados: se les pide que se registren)
- **Los íconos importados de la bandeja de Windows ahora reciben el aviso "se creó una barra nueva" directo en su ventana.** El aviso de difusión no llega a las ventanas internas (sin pantalla) que usan muchos programas de bandeja, por eso no se re-registraban. Si la app se registra, reemplaza al ícono importado y McBar pasa a tener sus datos reales, y el clic funciona para cualquier programa, sin casos especiales. Si el programa corre como administrador, Windows lo rechaza y todo queda como antes.
- Al registrarse un ícono real se descartan los importados de la misma ventana.
- El caso especial de Seguridad de Windows (1.9.38) se mantiene como respaldo.

## 1.9.38 — 25/11/2026 (Seguridad de Windows abre al tocar su ícono)
- **El ícono de Seguridad de Windows (Defender) no hacía nada al tocarlo.** Ignora el clic que McBar le reenvía, así que ahora el clic izquierdo abre Windows Security directamente con su protocolo (`windowsdefender:`). El clic derecho sigue por el camino de antes.
- Se descartó leer la bandeja desde `HKCU\Control Panel\NotifyIconSettings`: esas entradas solo traen GUID y ruta del programa (sin tooltip, UID ni estado), así que no sirven para saber qué íconos están activos ni para hacerles clic.

## 1.9.37 — 25/11/2026 (UI Automation: se descartan los botones del sistema en español)
- Con el registro de la 1.9.35 se vio que, en Windows 11 en español, los botones de red, batería y "Mostrar escritorio" tienen la clase `SystemTray.AccentButton` / `SystemTray.ShowDesktopButton` y el mismo Id que las apps. Ahora se descartan por clase y por nombre.

## 1.9.36 — 25/11/2026 (se apaga la lectura experimental por UI Automation)
- **Aparecían íconos con una R, una P y una M que al tocarlos abrían la barra de Windows.** Eran botones del propio Windows (red, batería, etc., en español) que la lectura por UI Automation tomaba por apps. Ahora solo se importa un ícono si se encuentra el programa al que pertenece; si no, se ignora (y queda anotado en el registro).
- **Ya no se usa Win+B ni se deja la barra de Windows a la vista**: eso dejaba la barra trabada.
- **La lectura por UI Automation pasa a ser experimental y viene APAGADA.** Se prende en Preferencias → Bandeja del sistema → "Experimental: leer también la bandeja de Windows 11 (UI Automation)".

## 1.9.35 — 25/11/2026 (bandeja UI Automation: la barra escondida no mostraba nada)
- **UI Automation no veía ningún ícono.** El registro de la 1.9.34 mostró que, con la barra de Windows escondida (`SW_HIDE`), Windows no arma el contenido de la bandeja y el árbol quedaba vacío. Ahora, para cada lectura, McBar "estaciona" la barra un instante (visible pero fuera de pantalla gracias al auto-ocultar, sin Win+B), la lee con reintentos y la vuelve a esconder. La lectura se hace cada ~45 s (antes 10 s) para no tocar la barra tan seguido.

## 1.9.34 — 25/11/2026 (bandeja de Windows 11 leída por UI Automation)
- **Los íconos "siempre visibles" de la bandeja de Windows 11 (NVIDIA y similares) ahora aparecen.** Desde Windows 11 22H2 la bandeja dejó de ser una barra clásica y el método que usaba McBar (leer la memoria del Explorador) solo veía los íconos ocultos (los del "^"). Ahora McBar además recorre la bandeja nueva con **UI Automation**, la vía que Windows ofrece para eso, y suma esos íconos a su barra. Se revisa cada ~10 segundos junto con el método anterior; los íconos que ya llegaron por otro camino no se duplican.
- **Cómo se abren.** Clic izquierdo: McBar "invoca" el botón real de la bandeja (igual que tocarlo). Clic derecho (menú): UI Automation no tiene clic derecho, así que McBar muestra la barra de Windows un momento (como Win+B), hace el clic con el mouse sobre el botón y deja el mouse donde estaba.
- **El dibujo del ícono** no lo entrega UI Automation: McBar busca el programa dueño por el nombre del ícono y usa su ícono; si no lo encuentra, muestra un círculo con la inicial.
- **Nuevo ajuste** en Preferencias → Bandeja del sistema: "Leer también los íconos de la bandeja de Windows 11". Viene prendido.
- **Diagnóstico.** Si en tu versión de Windows no se encuentra ningún botón, McBar deja una sola vez en `mcbar.log` el árbol de la barra de Windows ("Bandeja UIA: no se encontró ningún botón…"), para poder ajustar los nombres de clase.
- Interno: reglas puras en `Core/TrayUiaRules.cs` (con tests), lectura y clics en `Native/TrayUia.cs`.

## 1.9.33 — 25/11/2026 (bandeja: ahora SÍ abren al tocarlas)
- **Los íconos que McBar importa de Windows (NVIDIA, Defender, MagnAir…) no abrían al tocarlos.** Como McBar los lee de la bandeja real, no sabe qué "formato de clic" esperan (las apps nuevas usan uno y las viejas otro). Ahora, para esos íconos, McBar manda el clic en **los dos formatos**: la app usa el que entiende y descarta el otro. Así abren y muestran su menú igual que WhatsApp.

## 1.9.32 — 25/11/2026 (bandeja: aparecen los íconos que faltaban, como NVIDIA y Defender)
- **Faltaban íconos en la bandeja (NVIDIA, Seguridad de Windows/Defender y otras apps).** El motivo: esas apps ya estaban abiertas antes de McBar y no "se vuelven a anunciar" cuando McBar arranca, así que McBar nunca las veía. Ahora McBar **lee los íconos que ya están en la bandeja real de Windows** (la que McBar esconde), incluidos los íconos ocultos, y los suma a su barra. Vuelve a revisar cada ~10 segundos por si aparece alguno nuevo. Para esto McBar tiene que correr como la app normal (por eso, si lo abrís "como administrador", la bandeja no anda).
- Nota: si una de estas apps igual no abre al tocar su ícono, es por el formato del clic y lo seguimos afinando; lo importante de esta versión es que **aparezcan**.

## 1.9.31 — 25/11/2026 (ayudante del systray: no se cuelga y abre las apps)
- **McBar se colgaba al tocar varias veces un ícono de app que corre como administrador.** El clic se le reenviaba al ayudante escribiéndolo en la "tubería" desde el mismo hilo de la interfaz; si el ayudante no la estaba leyendo, esa escritura se trababa y McBar se congelaba. Ahora los clics se encolan y los manda un hilo aparte: reenviar nunca congela la interfaz.
- **Los íconos de apps-administrador no abrían la app.** Por lo de arriba, los clics quedaban trabados sin llegar. Además, ahora el ayudante (que corre como administrador) habilita el "paso al frente" antes de reenviar el clic, para que la app pueda mostrar su ventana o su menú adelante.

## 1.9.30 — 24/11/2026 (pantalla completa + ayudante del systray, arreglos)
- **Ventanas maximizadas con un hueco abajo (y el "movimiento raro" al maximizar).** Pasaba cuando el Explorador le sacaba el "ocultar automáticamente" a su barra: Windows le volvía a reservar el alto, las ventanas maximizadas quedaban con un espacio abajo y McBar tenía que reacomodarlas a mano (de ahí el salto incómodo). Ahora McBar detecta eso y le vuelve a poner el "ocultar automáticamente" a la barra de Windows; así es Windows el que devuelve la pantalla completa, sin pelear con el área de trabajo y sin sacudir las ventanas.
- **Error del ayudante del systray repetido en el registro** ("Todas las instancias de canalización están en uso"). Al apagar/prender la opción o al reiniciarse la bandeja, quedaba un hilo viejo colgado reteniendo la tubería y el nuevo chocaba una y otra vez. Ahora, al frenar, la tubería se cierra bien (destraba el hilo) y, si algo la ocupa, se reintenta más espaciado y se avisa una sola vez.

## 1.9.29 — 24/11/2026 (ayudante del systray: permiso una sola vez)
- **El ayudante ya no pide permiso cada vez que prendés la PC.** Antes, la copia que corre como administrador se abría "a demanda" y Windows pedía permiso (UAC) en cada arranque. Ahora, cuando prendés **Preferencias → Bandeja del sistema → "Permitir abrir íconos de apps que corren como administrador"**, McBar registra una **tarea programada** que abre el ayudante automáticamente al iniciar sesión, con privilegios máximos y **sin volver a pedir permiso**. El permiso se pide **una sola vez**: al prender la opción (para crear la tarea) y al apagarla (para sacarla).
- **Cómo funciona por dentro**: McBar (normal) deja una "tubería" lista desde el arranque; la tarea programada abre `McBar.exe --trayhelper` como administrador al iniciar sesión y esa copia se conecta a la tubería y reenvía los clics a los íconos de apps que corren como administrador (NVIDIA y similares). Si McBar se cierra, el ayudante queda en reposo reintentando conectarse; no muestra ventanas.
- **Texto de pantalla cambiado** (en la opción de Bandeja del sistema): "(pide permiso al iniciar)" → "**(pide permiso una sola vez)**".
- **Ícono en el menú Inicio y desinstalar, desde Preferencias.** Nueva sección **Preferencias → Instalación** con dos botones: **"Crear acceso directo en el menú Inicio"** (deja el ícono de McBar en el menú Inicio, apuntando a la copia que está corriendo; sirve también si lo estás probando sin instalar) y **"Desinstalar McBar…"** (devuelve la barra de Windows como estaba, saca accesos directos y registro, y borra McBar; los ajustes quedan guardados). Si lo estás probando sin instalar, también aparece ahí el botón "Instalar McBar…". En la versión de Microsoft Store esta sección no aparece (la instalación/desinstalación la maneja Windows).
- **Textos de pantalla nuevos** (sección Instalación): título "Instalación"; "McBar se está ejecutando sin instalar." / "McBar está instalado en esta PC."; botones "Crear acceso directo en el menú Inicio", "Instalar McBar…", "Desinstalar McBar…"; y el texto de ayuda de esa sección.

## 1.9.28 — 24/11/2026 (ayudante del systray)
- **Íconos de apps que corren como administrador (NVIDIA y similares)**: Windows no deja que un programa normal les mande el clic. Ahora, si prendés **Preferencias → Bandeja del sistema → "Permitir abrir íconos de apps que corren como administrador"**, McBar abre una copia de sí mismo como administrador (pide permiso una vez) que sí puede reenviarles el clic. Así esos íconos abren la app y muestran el menú. Es opcional y viene apagado. La copia ayudante no muestra ventanas y se cierra junto con McBar.

## 1.9.27 — 24/11/2026
- **Visor de emojis (como el Visor de caracteres de macOS)**: con **Win+Mayús+E** (o desde el menú de McBar → "Visor de emojis") se abre un panel con emojis por categoría; al tocar uno, se escribe en la app que estás usando (sin robarle el foco). Se apaga el atajo en Preferencias → Teclado.
- **Protector de pantalla**: fondo negro con un reloj grande que cambia de lugar cada tanto; se cierra con cualquier tecla, clic o movimiento. Se lanza desde el menú de McBar → "Protector de pantalla" o poniéndolo en una esquina activa (Preferencias → Esquinas activas).

## 1.9.26 — 24/11/2026
- **Leer en voz alta (como "Contenido hablado" de macOS)**: seleccionás texto en cualquier lado, apretás **Win+Mayús+L** y McBar lo lee con la voz de Windows. Volver a apretar lo corta. También desde el menú de McBar → "Leer en voz alta la selección". Se apaga en Preferencias → Teclado. El portapapeles queda como estaba.

## 1.9.25 — 24/11/2026
- **Marcado de capturas (como el editor rápido de macOS)**: al tocar la miniatura que aparece tras una captura, se abre un editor con Lápiz, Flecha, Rectángulo, Resaltar y Texto, con colores y Deshacer. Botones Copiar, Guardar y Listo. También desde el menú de la miniatura → "Marcar". Lo guardado sale a resolución real.

## 1.9.24 — 24/11/2026
- **Texto en vivo (OCR, como Live Text de macOS)**: elegís una zona de la pantalla y McBar copia el texto que haya en la imagen (un cartel, un PDF escaneado, una foto) al portapapeles. Atajo **Win+Mayús+T**, o desde el menú de McBar → "Copiar texto de la pantalla (OCR)". Se puede apagar en Preferencias → Teclado. Usa el OCR que ya trae Windows.

## 1.9.23 — 24/11/2026
- **Modo noche (como Night Shift de macOS)**: entibia los colores de la pantalla de noche para descansar la vista. En Preferencias → General: "Modo noche (pantalla cálida de noche)", "Modo noche todo el día (no solo de noche)" e "Intensidad del modo noche". De fábrica va de 20:00 a 07:00. Al apagarlo o salir de McBar, la pantalla vuelve a los colores normales.

## 1.9.22 — 24/11/2026
- **Dock: "Abrir al iniciar sesión"**: al hacer clic derecho en una app fijada → Opciones, ahora hay "Abrir al iniciar sesión", como en macOS (Opciones → Open at Login). Si lo tildás, esa app arranca sola con Windows; si lo destildás, deja de hacerlo.

## 1.9.21 — 24/11/2026
- **Preferencias ordenadas**: las pestañas quedaron en un orden con criterio — primero General, después lo que se ve (Dock, Barra superior, Isla, Launchpad), después los comportamientos (Notificaciones, Teclado, Esquinas activas), después Bandeja del sistema, Widgets, Estilo Mac, Personalización y, al final, Diagnóstico. Las parientes quedan juntas (la barra con la isla, el teclado con las esquinas). No cambió ningún ajuste ni ningún texto, solo el orden.

## 1.9.20 — 24/11/2026 (diagnóstico del systray)
- El log de la 1.9.19 mostró que, incluso con el arreglo del foco, algunos íconos no reaccionan (WhatsApp sí; los que corren como administrador no). Se agrega al registro si Windows rechaza el envío del clic por seguridad (UIPI, error 5 = el programa corre como administrador). Con eso se confirma la causa antes de agregar la opción de ejecutar McBar como administrador.

## 1.9.19 — 24/11/2026 (systray)
- **Íconos del área de notificaciones que no abrían la app ni mostraban menú**: el registro confirmó que el clic se reenviaba bien, pero el programa no podía traer su ventana/menú al frente por el bloqueo de foco de Windows. Ahora McBar baja ese bloqueo mientras está abierto (y lo devuelve como estaba al cerrarse), que es lo que hace que el programa pueda pasar al frente. El intento de la 1.9.17 no servía porque soltaba el enganche antes de que el programa procesara el clic.

## 1.9.18 — 24/11/2026
- **Accesos directos de la instalación**: al instalar no quedaba el acceso directo en el menú Inicio (ni en el escritorio) porque se creaban con un método que fallaba sin aviso en la app de un solo archivo. Ahora se crean con la forma nativa de Windows. (McBar se instala en %LocalAppData%\Programs\McBar, no en "Archivos de programa", para no pedir permiso de administrador; eso es a propósito.)
- **Menú → "Abrir registro (diagnóstico)"**: nueva opción en el menú de McBar (arriba a la izquierda, en el menú del sistema) que abre el `mcbar.log`, para diagnosticar cosas como los íconos del área de notificaciones sin tener que buscar el archivo a mano.

## 1.9.17 — 24/11/2026 (systray)
- **Íconos del área de notificaciones que no abrían ni mostraban menú**: como la barra de McBar nunca toma el foco, Windows no dejaba que el programa trajera su menú al frente. Ahora McBar engancha su hilo al del programa y le habilita el paso al frente antes de reenviar el clic, que es lo que hace la barra de Windows. El registro de diagnóstico de la 1.9.15 sigue estando por si algún programa necesita algo más.

## 1.9.16 — 24/11/2026
- **Cerrar apps desde el Organizador visual (Stage Manager)**: cada miniatura de la franja ahora tiene una crucita arriba a la izquierda (aparece al pasar el mouse por encima) para cerrar esa app, como en macOS. Cierra todas las ventanas de esa app y la saca de la franja.

## 1.9.15 — 24/11/2026 (diagnóstico del systray)
- Se revierte el cambio de la 1.9.14 en los clics del área de notificaciones: duplicaba el "apretar" y podía empeorar las cosas. Vuelve a la secuencia correcta (un mensaje por acción).
- Se agrega un registro de diagnóstico: cada vez que tocás un ícono del área de notificaciones queda anotado en `mcbar.log` qué se le reenvía y a qué ventana. Sirve para encontrar por qué algunos programas no abren ni muestran menú.

## 1.9.14 — 24/11/2026
- **Íconos del área de notificaciones (systray) que no respondían**: algunos programas no abrían al tocarlos ni mostraban el menú con el clic derecho. Ahora McBar trae la ventana del programa al frente antes de reenviar el clic y manda la secuencia completa (apretar y soltar), que es lo que esos programas esperan.
- **Arrastrar un archivo a otra ventana (como en la barra de Windows)**: si dejás un archivo arrastrado un momento sobre una miniatura de la franja del Organizador visual, o sobre el ícono de una app abierta en el Dock, esa ventana viene al frente para que sueltes el archivo adentro. McBar no se queda con el archivo, solo trae la ventana.

## 1.9.13 — 24/11/2026 (arreglo)
- **La Papelera se ve como está**: si borrás o recuperás archivos por fuera de McBar (desde el Explorador, o vaciándola en otro lado), el ícono del Dock ahora se actualiza solo a lleno o vacío. Antes a veces quedaba "vacía" estando llena, porque solo se refrescaba al soltarle algo encima.
- **Ícono de apps de la Store empaquetadas (WhatsApp y similares)**: cuando Windows no deja sacar el identificador de la app y su .exe está escondido en WindowsApps, McBar usa el ícono de la propia ventana en vez del genérico. Así WhatsApp muestra su ícono de verdad en el Dock.

## 1.9.12 — 24/11/2026
- **Todo se adapta a la pantalla de entrada**: el tamaño del Dock (y su ampliación) se calcula según la pantalla de cada monitor (en 1080p queda como siempre, 52; en una notebook de 1366×768, más chico; en pantallas grandes, más grande, con tope). Preferencias → Dock → **"Tamaño automático según la pantalla"** (prendido); mover "Tamaño" o "Tamaño ampliado" lo pasa a manual. Quien ya había cambiado el tamaño lo conserva. Los paneles (widgets, Centro de control, etc.) no pasan del borde de abajo en pantallas chicas. El Launchpad ya se adaptaba desde la 1.9.10.
- **El Dock arranca con las apps que ya tenías fijadas en la barra de Windows** (en el orden en que se fijaron), más el Launchpad y el Explorador. Solo si no había nada fijado se ponen las apps de ejemplo. Vale para la primera vez que se abre McBar (también en la edición de la Store, que no tiene instalador).

## 1.9.11 — 24/11/2026 (arreglo)
- **Cartel al tirar íconos del Dock a la Papelera**: al arrastrar un ícono del propio Dock encima de la Papelera aparece "Quitar del Dock" (o "Cerrar app" si es una app abierta sin fijar) y al soltarlo se quita con la nubecita. Antes el cartel solo salía con archivos y el ícono se reacomodaba o armaba una carpeta.
- El cartel "Mover a la Papelera" para archivos ahora aparece también con el mouse un poco por encima de la Papelera.

## 1.9.10 — 24/11/2026
- **Launchpad que se adapta a la pantalla**: la cantidad de columnas y filas, el tamaño de los íconos y los márgenes ahora dependen del tamaño de la pantalla. En pantallas chicas (por ejemplo notebooks de 1366×768) los íconos se achican y los nombres se ven enteros; en pantallas grandes queda igual que antes (7×5).
- **Cuadro de búsqueda del Launchpad**: ahora es una píldora de vidrio oscuro con el texto blanco; con el tema Claro salía como un rectángulo blanco donde no se leía nada.

## 1.9.9 — 24/11/2026 (arreglo)
- **La barra de arriba reserva su lugar como la barra de tareas**: en modo barra, McBar ahora la registra en Windows como barra de escritorio (igual que la barra de tareas de Windows). Así es Windows el que le guarda el lugar: las ventanas maximizadas, las acopladas y los íconos del escritorio quedan siempre debajo, sin depender de que el Explorador no pise el área de trabajo. Al cerrar McBar o pasar a la píldora, el lugar se devuelve.

## 1.9.8 — 24/11/2026 (arreglo)
- **La barra de arriba (modo barra) ya no tapa ventanas ni íconos del escritorio**: al arrancar, el Explorador devolvía la pantalla entera mientras escondía su barra, y McBar volvía a reservar el lugar sin avisar a las ventanas; las maximizadas, las acopladas y los íconos del escritorio quedaban debajo de la barra. Ahora se avisa a todos (al arrancar, cuando el Explorador se reinicia y cada vez que se pierde el lugar de la barra), y McBar baja las ventanas que quedaron con la barra de título debajo.

## 1.9.7 — 23/11/2026
- **Cartel en la Papelera**: al arrastrar un archivo encima de la Papelera del Dock aparece "Mover a la Papelera".
- **Carpetas y pilas que se cierran solas**: las carpetas de apps y las pilas (abanico, cuadrícula o lista) se cierran al sacar el mouse de ellas y del Dock por un momento (menos de un segundo); antes quedaban abiertas hasta hacer clic afuera. Preferencias → Dock → **"Cerrar carpetas y pilas al sacar el mouse"** (viene prendido).

## 1.9.6 — 23/11/2026 (arreglo)
- **Ventanas maximizadas que quedaban con el hueco del Dock** (sobre todo el Explorador): cuando el Dock se esconde o vuelve por una ventana maximizada, algunas apps no se acomodaban solas y había que achicarlas y volver a maximizarlas. Ahora McBar las acomoda.
- **Capturas al portapapeles**: cada captura (Win+Mayús+3, 4 o 5) además de guardarse queda copiada, lista para pegar con Ctrl+V.

## 1.9.5 — 23/11/2026 (arreglo)
- **Fondo de "Ver todas las ventanas" (Win+Tab) con buena calidad**: la 1.9.3 usaba una copia muy chica del fondo de pantalla estirada a toda la pantalla y se veía pixelada. Ahora usa una copia más grande con un difuminado suave de verdad.

## 1.9.4 — 23/11/2026 (arreglo)
- **Organizador visual**: la franja de la izquierda ya no bloquea lo que tiene debajo. Antes, con una app en la franja, no se podía usar nada en esa columna de la pantalla (por ejemplo los íconos del escritorio); ahora solo las miniaturas reciben el mouse.

## 1.9.3 — 23/11/2026
- **Vista de todas las ventanas (Win+Tab) sin fondo negro**: ahora el fondo es el fondo de pantalla difuminado y oscurecido. El desenfoque de Windows que usaba antes en muchas PCs no funcionaba y quedaba todo negro.
- **El Dock (y la isla) se esconden de verdad con una ventana maximizada**: para decidir si hay una ventana maximizada ahora solo cuentan las ventanas grandes; antes una ventanita común por encima (un chat, un aviso, un diálogo) hacía que el Dock quedara fijo y la ventana maximizada dejara el lugar libre abajo.
- Herramienta `tools/store/gen_arte.py`: logo en alta resolución e imágenes de la ficha de la Store.

## 1.9.2 — 23/11/2026
- **Edición Microsoft Store**: el mismo código se compila también como paquete MSIX (`McBar-Store.msix`, lo arma el workflow) para publicar gratis en la Store (Microsoft firma el paquete). Igual a la de siempre salvo: no tiene instalador propio ni "Instalar McBar…" (instala y actualiza la Store); "Abrir McBar al iniciar Windows" usa la tarea de inicio del paquete; los ajustes quedan en la carpeta del paquete. Ver `packaging/store` y `docs/DESARROLLO.md`.
- La guía de desarrollo pasó a `docs/DESARROLLO.md`.

## 1.9.1 — 23/11/2026
- **Menos barra de Windows al iniciar**: McBar esconde la barra de Windows apenas arranca (antes esperaba a cargar el tema y el seguimiento de ventanas). Nueva opción en General, prendida: **"Abrir sin la espera de Windows al iniciar"**: Windows deja de esperar unos segundos antes de abrir los programas de inicio, así McBar aparece antes (aplica también a los otros programas de inicio; se vuelve a como estaba al apagarla o al desinstalar). Para que todo esto funcione tiene que estar prendido "Abrir McBar al iniciar Windows". Además, al apagar la PC se usa también el aviso de cierre de WPF, para que la barra quede escondida para el próximo inicio.
- **Botón de apagado en el Dock**, al lado de la Papelera (opcional): Preferencias → Dock → "Botón de apagado en el Dock", o clic derecho en el Dock → Agregar al Dock → Botón de apagado. Al tocarlo: Suspender, Reiniciar…, Apagar…, Bloquear pantalla, Cerrar sesión… (reiniciar, apagar y cerrar sesión piden confirmación).

## 1.9.0 — 23/11/2026 (revisión del panel de widgets)
- **Paneles sin el rectángulo claro**: Notificaciones y widgets, Centro de control, Clima, Wi-Fi, Bluetooth y Sonido usaban el desenfoque de Windows, que en Windows 11 no respeta las esquinas redondeadas: se veía un recuadro claro detrás del panel y el texto blanco casi no se leía. Ahora son transparentes de verdad (como la píldora): con el tema Vidrio, vidrio oscuro que "Transparencia del vidrio" regula, sin bajar de un mínimo para que se lea; con Claro u Oscuro, casi opacos.

## 1.8.9 — 23/11/2026
- **El Dock se esconde igual que la píldora**: con una ventana maximizada en ese monitor, el Dock se esconde (como en ocultación automática) y vuelve al llevar el mouse abajo; la ventana usa toda la pantalla. Al no quedar ventanas maximizadas vuelve a quedar fijo. Preferencias → Dock → **"Esconder el Dock con ventanas maximizadas"** (viene prendido). En pantalla completa ya se escondía.

## 1.8.8 — 23/11/2026
- **Instalar mientras se prueba**: si McBar se está usando "sin instalar", aparece **"Instalar McBar…"** en el menú de McBar (arriba a la izquierda o en la píldora) y como botón abajo en Preferencias. Abre el instalador (con "Ahora no" en vez de "Probar sin instalar"); al terminar, se abre la copia instalada y la de prueba se cierra sola, sin que vuelva a aparecer la barra de Windows. Los ajustes quedan iguales.

## 1.8.7 — 23/11/2026 (transparencia real)
- **Píldora de vidrio transparente de verdad**: ahora se ve lo que realmente está detrás (también las ventanas), nítido y sin desenfoque, con un tinte oscuro encima. "Transparencia del vidrio" regula ese tinte (0 casi opaca, 100 casi invisible, con un mínimo para que la hora se siga leyendo). Reemplaza el vidrio pintado con el fondo de pantalla de la 1.8.6.

## 1.8.6 — 23/11/2026 (arreglo)
- **Píldora de vidrio sin el rectángulo claro**: el desenfoque de Windows que se agregó en la 1.8.5 no respeta la forma redondeada en Windows 11 y se veía un recuadro alrededor de la píldora. Ahora el vidrio lo pinta McBar: la parte del fondo de pantalla que queda detrás de la píldora, difuminada, con un tinte que cambia con "Transparencia del vidrio" (sin bajar tanto que no se lea la hora). Sigue al fondo si cambia (por ejemplo con el fondo según la hora). Si el fondo es un color liso, queda el degradé de antes.

## 1.8.5 — 23/11/2026
- **Píldora de vidrio de verdad**: con Isla dinámica → Estilo → Vidrio, la píldora vuelve a tener el fondo difuminado detrás (desde la 1.6.1 dependía de "Desenfoque detrás del Dock", que se sacó, y había quedado sin efecto). Y **"Transparencia del vidrio" también la cambia**, igual que a Preferencias, paneles y Dock.
- **.icns de macOS** (los dos Launchpad de prueba tienen PNG adentro, del formato moderno): el PNG ahora se copia aparte y se abre ignorando perfiles de color y metadatos; si Windows igual no puede, se prueba con el decodificador de PNG directo y con los otros tamaños del archivo. El registro anota el motivo.
- Preferencias: los nombres de las barras y de los selectores ("Apariencia", "Transparencia del vidrio", "Oscuro desde las"…) ahora tienen el mismo tamaño de letra que los interruptores, y las horas se ven como "19:00".

## 1.8.4 — 23/11/2026 (arreglo)
- **Ícono .icns que "no cambiaba"** (con el Launchpad): si McBar no podía leer el archivo, dejaba el ícono de siempre sin avisar. Ahora prueba el archivo al elegirlo y, si no se puede, avisa con un cartel y no lo guarda.
- Los .icns viejos ahora también se leen: colores comprimidos con su máscara (it32/ih32/il32/is32 + t8mk/h8mk/l8mk/s8mk) y ARGB (ic04/ic05). Lo único que no se puede leer es JPEG 2000 (Windows no lo trae); el registro anota qué tipos trae el archivo.

## 1.8.3 — 23/11/2026
- **Preferencias de vidrio** (con el tema Vidrio): la ventana de Preferencias ahora es de vidrio, como el del iPhone: se ve el fondo difuminado a través (acrílico de Windows 11; en Windows 10 el desenfoque de siempre). "Transparencia del vidrio" también la cambia (antes no le hacía nada).
- **Abrir Preferencias**: si la ventana estaba minimizada o tapada, ahora vuelve al frente (antes parecía que "no abría"). Si algo falla al armarla, avisa con un cartel y lo anota en el registro.
- **Carpetas de apps en el Dock, como en Android**: arrastrá una app y dejala un momento encima de otra (la de abajo se pone transparente) → al soltar se arma una carpeta en ese lugar. Arrastrar más apps encima las agrega. El ícono muestra las primeras 4 apps; al tocarla se abre un panel con todas (clic abre la app o la trae si ya está abierta). Clic derecho en la carpeta: Cambiar el nombre…, Deshacer la carpeta, Quitar del Dock. Clic derecho en una app de la carpeta: Sacar de la carpeta (si queda una sola, la carpeta se deshace). También: clic derecho en una app fija → Opciones → Agregar a una carpeta.

## 1.8.2 — 23/11/2026
- **Íconos .icns de macOS**: se pueden usar en "Cambiar ícono…" (Dock y Launchpad) y en los paquetes de íconos (una carpeta con .icns funciona igual que con .png). McBar toma de adentro la imagen PNG del tamaño justo. Los .icns muy viejos (Mac OS X 10.6 o antes), que guardan el ícono en otro formato, no se leen y queda el ícono original (se anota en el registro).
- Compilación: `Core/TrafficLights.cs` y `Panels/TrafficLightsWindow.cs` quedan vacíos (el zip no borra archivos del repo y los viejos usaban ajustes que ya no existen; CS1061).

## 1.8.1 — 23/11/2026 (arreglos y pedidos )
- **La tecla Windows ya no abre Inicio junto con el Launchpad**: McBar ahora no deja que Windows vea la tecla sola (antes usaba un truco que en algunas versiones de Windows 11 ya no alcanza). Los atajos de Windows (Win+E, Win+D, Win+flechas, Win+Mayús+S, Win+V, Win+L…) siguen andando.
- **Al minimizar, los menús de la ventana se van y el foco pasa al escritorio** (como el Finder en macOS) si no queda otra app. Además la barra solo muestra menús de ventanas de apps de verdad (Windows a veces le daba el foco a una ventana invisible).
- **Cerrar escritorios virtuales**: en Win+Tab, al pasar el mouse por un escritorio aparece una ×, y con clic derecho "Cerrar escritorio". Sus ventanas pasan al escritorio de al lado.
- **Cada pila del Dock con su forma**: clic derecho en Descargas o en una carpeta del Dock → **Mostrar como** → Abanico, Cuadrícula, Lista o "Como en Preferencias". En Estilo Mac se explica qué son las pilas y hay un botón **"Agregar una carpeta al Dock…"** (también se puede arrastrar una carpeta al Dock).
- **Textos de Preferencias que se cortaban**: ahora bajan de renglón.
- **Se sacaron los botones de colores** sobre las ventanas (no quedaban bien).
- **Forma de los íconos "Como en Mac": cada app con su color**. La placa detrás de los íconos sueltos ya no es casi blanca para todos: toma el color principal de cada ícono (degradé suave del mismo tono), así el Dock y el Launchpad quedan de colores. Los íconos grises quedan sobre gris claro.

## 1.8.0 — 23/11/2026 (etapa: Estilo Mac, pedido de Pedido: "todo, pero que sean opciones")
Pestaña nueva **Preferencias → Estilo Mac**. **Todo es opcional y viene apagado**; cursores y sonidos vuelven a los anteriores al apagar la opción (y al desinstalar McBar).
- **Modo oscuro automático**: Windows y las apps pasan a oscuro a la noche y a claro de día ("Oscuro desde las" 19 y "Claro desde las" 7, se cambian). Solo cambia al pasar de un horario al otro: si lo cambiás a mano en el medio, McBar no lo pisa.
- **Cursores estilo Mac**: juego propio de McBar (dibujado por código, no son los de Apple): flecha negra con borde blanco, manito, texto, flechas de tamaño, mover, cruz, prohibido, ayuda y una rueda de colores girando para "esperando". En 32, 48 y 64 px (Windows elige según el tamaño del puntero).
- **Sacudir el mouse para encontrarlo**: moverlo rápido de un lado a otro muestra un puntero grande un momento.
- **Sonidos del sistema estilo Mac**: sonidos cortos y suaves, propios de McBar (aviso, alerta, error, conectar/desconectar, papelera, captura).
- **Clic en el fondo de pantalla para ver el escritorio** (como macOS Sonoma): un clic en el fondo (no en un ícono) aparta las ventanas; otro clic las devuelve.
- **Organizador visual (Stage Manager)**: la app que usás queda al centro y las demás pasan a una franja con miniaturas a la izquierda; tocás una y vuelve. Si la ventana tapa la franja, aparece llevando el mouse al borde izquierdo.
- **Escritorios con la imagen del fondo** en "Ver todas las ventanas" (Win+Tab), en vez de los botoncitos con el nombre.
- **Botones de colores en las ventanas (experimental)**: rojo cierra, amarillo minimiza, verde maximiza, arriba a la izquierda de la ventana activa. Con lista de apps donde no se ponen (de fábrica navegadores, Explorador, VS Code y Office, que tienen cosas en ese lugar).
- **Capturas como en Mac**: Win+Mayús+3 (pantalla), Win+Mayús+4 (zona; Espacio = ventana con sombra; Esc = cancelar) y Win+Mayús+5 (barrita con las tres). Se guardan en el Escritorio (o la carpeta elegida) como "Captura de pantalla AAAA-MM-DD a las HH.MM.SS.png", con sonido de obturador y una miniatura abajo a la derecha (clic abre, arrastrar la lleva a otra app, clic derecho: abrir, copiar, mostrar en la carpeta, borrar).
- **Alt como Cmd**: Alt+C/V/X/Z/A/S/F/T/W/N/P/R/O = Ctrl+…; Alt+Q cierra la app, Alt+M minimiza, Alt+H oculta la app, Alt+Espacio abre el buscador. Alt+Tab y Alt+F4 siguen igual.
- **Menús reales de la app en la barra**: si la app tiene menú de Windows (programas clásicos), la barra muestra sus menús de verdad; si no (Chrome, Office, apps de la Tienda), quedan Archivo, Edición, Ver… como siempre.
- **Pilas del Dock**: Cuadrícula (como venía), **Abanico** (los archivos suben en curva, como macOS) o **Lista**.
- Los cursores, sonidos y el generador están en `tools/estilo-mac` (para volver a generarlos).

## 1.7.0 — 23/11/2026 (pedido de Pedido: fondos y pantalla de bloqueo)
- **Fondos de McBar "Ondas"**: cuatro fondos originales en 4K (3840×2160), hechos desde cero con inspiración en el estilo abstracto marrón y dorado de la última versión de macOS (no copian el de Apple): mañana (crema y dorado claro), tarde (dorado y ámbar), atardecer (naranja, rosado y bordó) y noche (ciruela casi negro con cintas en bronce). Misma composición en los cuatro, cambia solo la luz.
- Vienen **dentro de McBar.exe** y se copian a `%AppData%\McBar\fondos` al usarlos. Preferencias → Personalización → Fondo de pantalla según la hora → **"Usar los fondos de McBar"**: los pone en los 4 momentos y prende el cambio según la hora.
- **"Usar también en la pantalla de bloqueo"** (viene apagado): la misma imagen del momento va a la pantalla de bloqueo de Windows, que también se ve al iniciar sesión si está prendido «Mostrar la imagen de fondo de la pantalla de bloqueo en la pantalla de inicio de sesión». No pide administrador; si Windows lo bloquea (por ejemplo una política de empresa), solo se anota en el registro.

## 1.6.3 — 23/11/2026
- **Menús de una ventana minimizada (de nuevo)**: el arreglo de la 1.6.2 dependía de que Windows avisara al minimizar y en la PC de el usuario no alcanzó. Ahora, mientras la barra o la isla muestran los menús de una app, McBar vuelve a mirar cada 0,4 s si esa app sigue elegida, y además mira la ventana que tiene el foco en ese momento: si está minimizada, si nadie tiene el foco, o si es el escritorio o la barra de Windows, los menús se van.

## 1.6.2 — 23/11/2026
- **Dock e isla siempre a la vista en el Launchpad** (como en macOS): al abrir el Launchpad, el Dock (aunque esté en ocultación automática) y la isla o la barra quedan encima, la isla aparece aunque haya una ventana maximizada debajo, y el Launchpad deja abajo el lugar del Dock para que no queden íconos tapados. Tocar otra cosa del Dock cierra el Launchpad. (Corrige lo de la 1.6.1, que lo había entendido al revés.)
- **Al minimizar la app elegida, sus menús desaparecen enseguida** de la barra o la isla (antes quedaban hasta tocar el escritorio).

## 1.6.1 — 23/11/2026
- **Cambiar el ícono del Launchpad** (y de cualquier app del Dock): clic derecho → Ícono → "Cambiar ícono…" (.png, .ico, .jpg…). Se guarda una copia en `%AppData%\McBar\iconos-propios`. "Volver al ícono original" lo deshace.
- **Pasar una app abierta a las fijas del Dock arrastrándola**: una app abierta sin fijar se puede llevar entre las fijas; al soltarla ahí queda fijada en ese lugar.
- **Launchpad → Dock o escritorio**: la zona para "salir" del Launchpad es más grande (abajo donde están los puntitos y el Dock, arriba la búsqueda y los costados): apenas se lleva la app ahí, el Launchpad se cierra y se la suelta en el Dock o en el escritorio.
- **Con el Launchpad abierto el Dock ya no aparece por encima** (antes McBar lo volvía a subir a los pocos segundos).
- **Píldora en pantalla completa**: se esconde pero deja una rayita arriba al centro; al pasar el mouse por la rayita la píldora vuelve, y al sacar el mouse se vuelve a esconder.
- **La píldora también se esconde con una ventana maximizada** (como en pantalla completa: queda la rayita arriba y al pasar el mouse vuelve). Preferencias → Isla dinámica → "Esconder la isla con ventanas maximizadas" (viene prendido).
- **Avisos sin abrir la píldora**: tocar el globito con el número abre las notificaciones en un panel debajo, sin agrandar la píldora.
- **Transparencia del vidrio**: Preferencias → General → "Transparencia del vidrio" (con el tema Vidrio): 0 casi opaco, 50 como venía, 100 casi invisible. Cambia paneles, Dock, barra, tarjetas y etiquetas.
- **Apps de la Tienda que "desaparecían" del Dock al abrirlas** (como Configuración): al abrirse, su ventana todavía no dice de qué app es y McBar la tomaba como una app desconocida sin ícono (quedaba un lugar vacío y el ícono fijo no mostraba que estaba abierta). Ahora usa también el identificador que Windows le pone a la ventana, vuelve a probar hasta reconocerla y mientras tanto no la muestra.
- Se quitó **"Desenfoque detrás del Dock"** (rompía el Dock); queda siempre apagado, también para quien lo tenía prendido.

## 1.6.0 — 23/11/2026 (etapa: gráficos, como la vista previa aprobada)
- **Paneles con aspecto de macOS** (Centro de control, Widgets, Clima, Wi-Fi, Bluetooth, Sonido): vidrio más transparente (se ve más el fondo difuminado), esquinas más redondeadas (18), **sombra grande y suave** debajo y un **brillo fino arriba** en el borde.
- **Animación con resorte**: los paneles, el buscador y el Launchpad aparecen con un rebote chiquito, todos con la misma curva.
- **Buscador**: misma sombra y brillo; la sombra va en una capa aparte y ya no se recalcula con cada letra.
- **Menús** (barra, Dock, clic derecho): esquinas más redondeadas, sombra más grande y suave y brillo arriba.
- Tarjetas del Centro de control con esquinas de 14 y textos un poco más livianos.
- Compilación: `DockWindow.IconPixelSize` deja de ser `static` (usa la escala de su monitor; CS0120).

## 1.5.0 — 23/11/2026 (etapa: rendimiento)
- **Nítido en monitores con escalas distintas** (por ejemplo notebook al 125 % y monitor al 100 %): McBar ahora usa la escala de CADA monitor (antes tomaba la del principal para todos y en el otro se veía borroso o corrido). Dock, barra, isla, Launchpad, buscador, paneles, Alt+Tab, Win+Tab, vista previa, Quick Look, cartel de volumen y el ícono que se arrastra se ubican en píxeles reales del monitor donde están. Si una ventana pasa a un monitor con otra escala, se vuelve a acomodar sola.
- **Abrir el Launchpad y los paneles sin tironcitos**: McBar ya no vacía la memoria a la fuerza al cerrarlos (Windows tenía que volver a cargarla del disco la próxima vez).
- **Launchpad más fluido**: los nombres de las apps tienen una sombra dibujada una sola vez (antes, 81 sombras recalculadas en cada cuadro), y mientras se abre, se cierra o se pasa de página el contenido se dibuja como una sola imagen.
- **Íconos en memoria**: el Launchpad reutiliza los íconos ya cargados (la segunda vez abre al instante) y la memoria de íconos guarda hasta 400 y saca el más viejo (antes se vaciaba entera al pasar de 120).
- **Isla más suave**: mientras se agranda o se achica, su forma queda fija en vez de recalcularse 60 veces por segundo.
- **Medición** en Preferencias → Diagnóstico: cuadros por segundo del Dock en la última animación (y % con tironcitos) y cuánto tarda en aparecer el Launchpad.

## 1.4.1 — 23/11/2026 (arreglos)
- **Quitar del Dock arrastrando a cualquier lado**: apenas el ícono sale del Dock (hacia arriba o a los costados de la barra), lo sigue al mouse por toda la pantalla con el cartel "Quitar del Dock" / "Cerrar app", y al soltarlo hace la nubecita ahí mismo. Antes, unos centímetros arriba del Dock el ícono desaparecía.
- **Arrastrar del Launchpad al Dock oculto**: el Dock ahora sube entero al pasar algo arrastrando por encima (antes quedaba a mitad de camino) y se vuelve a esconder al terminar.
- **Apps del Launchpad al escritorio**: al soltar una app en el escritorio (o en cualquier carpeta) se crea su acceso directo, también para las apps de la Tienda.
- **Estilos que no cambiaban**: si una parte de McBar fallaba al aplicar los ajustes, las demás (Dock, isla, barra) no se enteraban; ahora cada una se actualiza por separado y el error queda en `mcbar.log`. Además, el estilo de la isla (Negro, Grafito, Vidrio, Color) ahora manda siempre; antes el tema Vidrio lo pisaba. Al elegir el tema Vidrio, la isla pasa a Vidrio una vez.

## 1.4.0 — 23/11/2026 (íconos de macOSicons)
- **McBar baja solo los íconos estilo Mac de tus apps** desde macOSicons.com (Preferencias → Dock → "Íconos de macOSicons.com"). Lee las apps instaladas (primero las del Dock, después las del Launchpad), busca cada una y baja su ícono a `%AppData%\McBar\iconos-macos`, que pasa a usarse como paquete de íconos. McBar no trae ningún ícono adentro: cada uno los baja con su propia cuenta.
- Necesita la **clave gratis** de una cuenta de macOSicons.com (se guarda cifrada con tu usuario de Windows; no va en los perfiles ni en las exportaciones).
- Cuida el **cupo** del plan gratis (50 búsquedas por mes): cuenta las que usa y frena; el mes siguiente sigue con las que falten.
- Solo usa un ícono si el nombre coincide (para no ponerle a una app el ícono de otra). Las apps sin ícono en macOSicons siguen con el suyo y se vuelven a probar en 30 días. Desinstaladores, "léame" y ayudas no se buscan.
- "Bajar solos los íconos de las apps nuevas": 2 minutos después de abrir McBar y cada 6 horas busca las apps que todavía no tienen.
- **Créditos**: cada ícono es de su autor; McBar guarda quién lo hizo en `creditos.txt` (botón "Ver créditos"), como piden los términos de macOSicons.

## 1.3.2 — 22/11/2026
- **Íconos con forma de Mac** (Preferencias → Dock → Forma de los íconos → "Como en Mac"): todas las apps del Dock, el Launchpad y Alt+Tab toman la forma de los íconos de macOS (cuadrado de esquinas suaves). Si el ícono ya llena su cuadro (apps de la Tienda con fondo), se le recortan las esquinas; si es un ícono suelto (casi todos los de Windows), va al centro de una placa de un color muy claro sacado del mismo ícono. Funciona también con los paquetes de íconos. Viene en "Original".
- Paquetes de íconos: se corrigió el comentario que decía que Papirus trae PNG (trae SVG, que todavía no se lee).

## 1.3.1 — 22/11/2026 (arreglos)
- **Si McBar se traba** (Dock e isla quietos): a los 5 segundos anota en `mcbar.log` qué estaba haciendo («La interfaz no responde hace…»), y a los 20 segundos guarda un informe en `%AppData%\McBar\errores` y **se reinicia solo**. Se puede apagar en Preferencias → Diagnóstico.
- **Instalador**: si antes se eligió "Probar sin instalar" con un `McBar.exe` en una carpeta y después se baja una versión NUEVA al mismo lugar, ahora vuelve a aparecer el instalador (antes se salteaba siempre).
- **Isla**: ya no deja una franja vacía de lado a lado arriba. La píldora flota sobre las ventanas (como en el iPhone) y las ventanas maximizadas usan toda la pantalla. Se aplica una sola vez al actualizar; quien prefiera la franja la vuelve a prender en Preferencias → Isla dinámica → "Dejar lugar arriba para la isla". De paso, McBar ya no "pelea" con el Explorador por el área de trabajo en ese caso.
- **Vista previa del Dock**: las ventanas minimizadas ya no salen finitas o vacías (se usa su tamaño normal); mientras Windows entrega la miniatura (o si no la da, como con ventanas de otro escritorio) se ve el ícono de la app en vez de un cuadro vacío; se vuelve a pedir la imagen a los 0,12 y 0,45 s. Aparece más rápido (0,4 s en vez de 0,55 s) y, con una vista previa abierta, al pasar a otro ícono cambia al instante.
- **La píldora ya no tapa los menús**: los menús que se abren desde la isla o la barra quedan por encima, y mientras hay un menú abierto McBar no vuelve a subir la isla. **Preferencias** se abre debajo de la isla/barra (y se achica si la pantalla es chica), así la parte de arriba no queda tapada.
- **Panel del temporizador** (también el del modo juego): los atajos de minutos van en un renglón y "minutos a mano + Iniciar" en otro; antes no entraban y quedaban cortados.
- README nuevo para GitHub con ilustraciones (`docs/img`).
- Compilación: `App.RemoveDesktopWidget` pasa a interno (CS0051).

## 1.3.0 — 22/11/2026 (etapa 13: personalización)
- **Perfiles** (Preferencias → Personalización): un perfil guarda TODOS los ajustes (Dock y apps fijadas, barra o isla, tema, widgets, esquinas…). Atajos "+ Trabajo" y "+ Juegos (con modo juego)", o cualquier nombre con "Guardar los ajustes actuales como perfil". Se cambia desde Preferencias ("Usar"), el menú de McBar → Perfil o el buscador (escribir el nombre del perfil). Al pasar a otro perfil, lo que cambiaste en el actual queda guardado en él. Cada perfil puede prender el **modo juego**.
- **Modo juego**: la tecla Windows sola no abre el Launchpad ni el Inicio, las esquinas activas no hacen nada, las notificaciones no aparecen en la isla (quedan en el centro) y el Dock se oculta solo y deja toda la pantalla. Se prende desde el Centro de control, el menú de McBar, el buscador ("modo juego") o Preferencias. Mientras está prendido, la isla y la barra muestran "Juego"; tocándolo se apaga.
- **Exportar / importar ajustes** (Preferencias → Personalización → Copia de seguridad): un .json con todos los ajustes y los perfiles. Al importar no se pisan los datos propios de la PC (estado de la barra de Windows, arranque con Windows).
- **Fondo de pantalla según la hora**: una imagen para la mañana (6), la tarde (12), el atardecer (18) y la noche (21). Si un momento no tiene imagen, sigue la anterior. Se revisa una vez por minuto y solo cambia cuando hace falta.
- Arreglos de compilación (venían de la 1.1.0): comillas rectas dentro de un texto de Preferencias → Calendarios y la secuencia `"\;"` en el lector de iCal (C# no la acepta; ahora `"\\;"`).

## 1.2.0 — 22/11/2026 (etapa 12: isla más viva)
- **Temporizador y cronómetro** (como las actividades en vivo del iPhone): mientras corren, la isla muestra la cuenta (se ensancha un poco) y la barra de menú un chip al lado del reloj. Tocándolos se abre el panel "Temporizador": atajos de 1, 5, 10 y 25 min, minutos a mano ("10", "1:30", "1,5"), Pausar / Seguir / Cancelar; cronómetro con décimas, Iniciar / Pausar / Reiniciar. Al terminar: notificación "¡Terminó el temporizador!" y tres sonidos de aviso. El temporizador sigue aunque se cierre el panel.
- Desde el **buscador** (Win+S): "temporizador 10", "timer 5 min", "temporizador 1:30", "temporizador 1 hora" o "cronómetro" + Enter.
- **Micrófono y cámara en uso**: puntito naranja (micrófono) o verde (cámara) en la isla y en la barra, con el nombre de la app al pasar el mouse. Se lee del registro de privacidad de Windows (el mismo de su ícono), cada 2 segundos. En el panel "Temporizador" aparece la lista y un clic lleva a la privacidad de Windows.
- **Descargas en vivo**: mientras Chrome, Edge, Firefox u Opera bajan algo a la carpeta Descargas, la isla y la barra muestran cuánto va (y "+1" si hay más de una); el panel muestra nombre, tamaño y velocidad. Al terminar: notificación "Descarga completa".
- Preferencias → Isla dinámica: tres interruptores nuevos (actividades en vivo, progreso de descargas, micrófono/cámara). Vienen prendidos.
- Todo se refresca una vez por segundo solo mientras hay algo en vivo; si no, no gasta.

## 1.1.0 — 22/11/2026 (etapa 11: widgets, calendario y recordatorios)
- **Widgets en el escritorio** (como macOS Sonoma): Reloj, Calendario, Clima, Recordatorios, Notas, Batería y Sistema. Se agregan en Preferencias → Widgets ("+ Reloj", etc.), quedan detrás de las ventanas, se mueven arrastrándolos (la posición se guarda) y se quitan con clic derecho.
- **Calendario de Google / Outlook** sin iniciar sesión: se pega el enlace iCal (Google: "Dirección secreta en formato iCal"; Outlook: enlace ICS de "Publicar calendario"). McBar lo baja cada 15 minutos y muestra los eventos: puntitos en los días del mes, "Próximos eventos" en el widget y en el panel del reloj, y **aviso 10 minutos antes** (notificación e isla). Entiende eventos de todo el día, zonas horarias y repeticiones (diaria, semanal con días, mensual, anual).
- **Recordatorios** en lenguaje natural: "comprar pan mañana 18:00", "llamar a Juan en 20 min", "turno 25/11 9:30", "pagar la luz el miércoles", "sacar la basura a las 23". A la hora avisa con una notificación (y en la isla). Se marcan como hechos tocando el círculo; clic derecho → Borrar. Están en el panel del reloj y como widget de escritorio. Se guardan en `%AppData%\McBar\recordatorios.json`.

## 1.0.0 — 22/11/2026 (etapa 10: más cosas de Mac)
- **Esquinas activas** (Preferencias → Esquinas activas): a cada esquina de la pantalla se le puede asignar Launchpad, Todas las ventanas, Escritorio, Buscador, Notificaciones, Centro de control o Bloquear pantalla. Se dispara dejando el mouse un instante; no actúa con pantalla completa ni arrastrando algo. Vienen todas apagadas.
- **Ventanas en mosaico**, como "Mover y cambiar tamaño" de macOS Sequoia:
  - Menú **Ventana → Mover y cambiar tamaño**: mitades, cuartos, tercios, dos tercios, Llenar, Centrar y "Volver al tamaño anterior".
  - Atajos: **Ctrl+Alt+flechas** (mitades), Ctrl+Alt+U/I/J/K (cuartos), Ctrl+Alt+Enter (llenar), Ctrl+Alt+C (centrar), Ctrl+Alt+Retroceso (como estaba). Con AltGr no se activan (para no molestar al escribir @ y otros signos).
  - Deja un margen chico entre ventanas y compensa el borde invisible de Windows para que queden justas.
- **Escritorios en Win+Tab**: arriba aparece una franja con los escritorios virtuales de Windows (el actual resaltado) para pasar de uno a otro con un clic, y "+" para crear uno nuevo.
- **Quick Look**: con un archivo elegido en el Explorador, la **barra espaciadora** muestra una vista previa grande: fotos, videos y audio (se reproducen), PDF (primera página), texto y código, carpetas (cuántos elementos tienen) y el resto con su miniatura de Windows. Espacio o Esc cierran, Enter o "Abrir" lo abren.
- Preferencias → Teclado: interruptores para Quick Look y los atajos de mosaico.
- El menú Ventana: "Vista de tareas" pasa a ser "Todas las ventanas" (la de McBar).

## 0.9.0 — 22/11/2026 (etapa 9: estabilidad)
- **Si McBar se cierra por un error**: guarda un informe en `%AppData%\McBar\errores`, devuelve la barra de Windows y el espacio de las ventanas a la normalidad, y **Windows lo vuelve a abrir solo** (el mismo mecanismo que usa Office). Si se cae 3 veces en 10 minutos no se reabre más, para no quedar en un círculo.
- Al volver a abrirse, avisa en las notificaciones que hubo un error y dónde quedó el informe.
- Los errores de tareas en segundo plano ya no pueden tirar la app: se anotan en el registro.
- **Consumo**: cada 10 minutos se anota en `mcbar.log` cuánta memoria, procesador, identificadores y objetos gráficos usa McBar (para encontrar pérdidas de memoria). En vivo en Preferencias → Diagnóstico, junto con la versión y un botón para abrir los informes de errores.
- La actualización automática se descartó.

## 0.8.0 — 22/11/2026 (etapa 8: ventanas estilo Mac)
- **Vista previa en el Dock**: dejando el mouse medio segundo sobre una app abierta aparecen miniaturas EN VIVO de sus ventanas (hasta 5) con su título; clic para ir a esa ventana, ✕ para cerrarla. Se puede apagar en Preferencias → Dock.
- **Alt+Tab estilo Cmd+Tab**: una fila con los íconos de las apps abiertas (la usada más recientemente primero, agrupando sus ventanas) y el nombre de la elegida. Tab / Mayús+Tab o flechas para moverse, soltar Alt para ir, Esc para cancelar.
- **Win+Tab: todas las ventanas** (como Mission Control): fondo desenfocado y las ventanas de la pantalla en una grilla con miniaturas en vivo, ícono y título. Clic o Enter para ir, flechas/Tab para elegir, Esc o clic en el fondo para salir.
- Preferencias → Teclado: interruptores para Alt+Tab y Win+Tab propios.
- Las miniaturas las dibuja Windows (DWM), igual que su propia barra: no consumen memoria de McBar. Las ventanas minimizadas no aparecen en Win+Tab (Windows no da su imagen).

## 0.7.0 — 22/11/2026 (etapa 7: Wi-Fi, Bluetooth y sonido propios)
Se abren tocando los íconos de la barra o de la isla, o las filas del Centro de control. Con la isla aparecen como cajón; con la barra, como panel. Ya no hace falta abrir Configuración de Windows.
- **Wi-Fi**: interruptor para prender/apagar, red conectada arriba, redes cercanas con barras de señal y candado; clic para conectarse (si hace falta, pide la contraseña ahí mismo) o para desconectarse. Si Windows no deja ver las redes (Windows 11 24H2 pide permiso de Ubicación), ofrece abrir ese permiso.
- **Bluetooth**: interruptor para prender/apagar y los dispositivos vinculados con su estado e ícono (auriculares, mouse, teclado, teléfono). Los de audio se conectan y desconectan con un clic. Los demás muestran su estado (se conectan solos al usarlos). "Agregar un dispositivo…" abre la vinculación de Windows.
- **Sonido**: volumen, **salida** (parlantes, auriculares, HDMI…) y **entrada** (micrófonos) con un clic; el elegido queda como predeterminado para todo. La isla se vuelve a enganchar al dispositivo nuevo.

## 0.6.0 — 22/11/2026 (etapa 6: Inicio, buscador y avisos)
- **Tecla Windows sola → Launchpad** en vez del menú Inicio. Los atajos con Windows (Win+E, Win+D, Win+L…) siguen funcionando: al apretar Windows McBar manda una tecla vacía, así Inicio no se abre al soltar.
- **Buscador tipo Spotlight** (Win+S o la lupa de la barra/isla): ventana de vidrio centrada con:
  - **Apps** (las del Launchpad).
  - **Calculadora**: "12*3+4", "15% de 300", "raiz(81)", "2^10", con coma o punto decimal; Enter copia el resultado.
  - **Configuración**: Wi-Fi, Bluetooth, Sonido, Pantalla, Fondo, Windows Update, etc., y las Preferencias de McBar.
  - **Archivos**: índice propio de Escritorio, Documentos, Descargas, Imágenes, Música, Videos y OneDrive (no usa el indexador de Windows). Ctrl+Enter muestra el archivo en su carpeta.
  - **Buscar en la web**.
  - Flechas para elegir, Enter para abrir, Esc para cerrar.
- **Teclas de volumen con cartel propio**: McBar cambia el volumen (de a 2, como Windows) y lo muestra en la isla, o en modo barra con un cartel de vidrio estilo macOS (ícono + 16 rayitas) abajo al centro. El cartel de Windows ya no aparece.
- **Preferencias → Teclado**: cada atajo (tecla Windows, Win+S, volumen) se puede apagar.
- Límite: el cartel de **brillo** de Windows no se puede reemplazar (esas teclas las maneja el equipo directamente); la isla igual muestra el brillo.

## 0.5.0 — 22/11/2026 (etapa 5: instalador y arranque)
- **Instalador propio estilo Mac**: McBar.exe es su propio instalador. Abierto desde fuera de la carpeta instalada muestra una ventana de vidrio con semáforo, el ícono flotando, opciones (iniciar con Windows, accesos directos en Inicio y escritorio, traer las apps fijadas de la barra de Windows, tema Vidrio), barra de progreso animada y pantalla de "¡Listo!".
  - Sin permisos de administrador: se instala en `%LocalAppData%\Programs\McBar`.
  - Aparece en **Aplicaciones instaladas** (nombre, versión, editor "Andrés Londero", ícono y tamaño).
  - **Actualizar**: abrir un McBar.exe más nuevo ofrece "Actualizar" y mantiene ajustes, apps fijadas y carpetas. Si la versión es igual o más vieja, abre la instalada.
  - **Desinstalar** desde Aplicaciones instaladas: pide confirmación, devuelve la barra de Windows tal como estaba, quita inicio automático, accesos directos y registro, y borra la carpeta. Los ajustes se conservan.
  - **Probar sin instalar** (o `--portable`): esa copia no vuelve a preguntar.
  - Las apps fijadas de la barra de Windows se copian a `%AppData%\McBar\Accesos` para que el Dock no las pierda si después se desfijan.
- **Arranque sin parpadeo**: al apagar o cerrar sesión, si McBar arranca con Windows, la barra de Windows queda oculta (ocultar automático), así al volver a entrar no aparece antes de que McBar abra.

## 0.4.4 — 22/11/2026
- **Isla sin app activa en un solo renglón**: cuando no hay ventana elegida, la primera fila quedaba solo con el logo de McBar. Ahora el logo pasa a la derecha, después de la bandeja, el clima, la red, el volumen y el reloj, y todo queda en una sola fila (la isla se achica). Al elegir una app vuelven las dos filas con sus menús.

## 0.4.3 — 22/11/2026
Pedidos :

**Launchpad**
- **Seleccionar varias**: Ctrl o Mayús + clic (o clic derecho → Seleccionar). Abajo aparece una barra con Ocultar, Mostrar, Nueva carpeta y Cancelar; el clic derecho sobre una seleccionada ofrece lo mismo y "Agregar a carpeta". Esc cancela.
- **Carpetas ocultables y movibles**: clic derecho → "Ocultar carpeta". Arrastrar una carpeta o una app al BORDE izquierdo/derecho de otra la mueve ahí (aparece una rayita blanca); al CENTRO de otra app arma o amplía una carpeta. El orden se guarda (`LaunchpadOrder`). Dentro de una carpeta abierta también se pueden reordenar.
- **El buscador muestra también lo oculto** (atenuado).
- **Efecto al pasar el mouse**: el ícono crece suave y aparece un brillo; los nombres tienen una sombrita para leerse sobre cualquier fondo. Carpetas con aspecto de vidrio.
- **Desinstalar…** (clic derecho), como en el menú Inicio: apps de la Tienda → su página en Configuración; apps de escritorio → su desinstalador registrado; si no se encuentra → Configuración → Aplicaciones instaladas.
- **Arrastrar al Dock o al escritorio, como los cajones de Android**: al llevar una app hacia abajo o a los bordes, el Launchpad se esconde; soltándola en el Dock queda fijada y en el escritorio Windows crea un acceso directo.

**Barra superior**
- **Menús solo con una app activa** (como GNOME): con el escritorio, todo minimizado o sin ventanas, desaparecen el nombre de la app y Archivo/Edición/Ver/Ventana/Ayuda; vuelven al elegir una app abierta.
- **Se quitó el modo Gota** (quien lo tenía pasa a la isla).
- **La píldora se oculta con videos y apps en pantalla completa**: la detección ahora reconoce los videos de Chrome/Edge (que siguen marcados como "maximizados") y no se confunde con ventanitas "siempre visibles" encima del video.

**Dock**
- **Estilo "Barra"**: ancha y flotante, parecida a la de Windows 11 (sin lupa, indicador en forma de rayita, resaltado al pasar el mouse).
- **Estilo "Solo íconos"**: sin fondo, solo los íconos con sus indicadores.
- **Resaltado al pasar el mouse** cuando no hay lupa.
- **Desenfoque**: con el desenfoque de Windows el fondo ya no se estira (la ventana del desenfoque no puede seguir cuadro a cuadro: se veía mal y volvían las esquinas) y el desenfoque va 1 px adentro del borde, tapando los escalones.
- **Paquetes de íconos**: Preferencias → Dock → "Paquete de íconos": una carpeta con .png/.ico (de RocketDock/ObjectDock, temas de Linux como Papirus, packs de macOS convertidos o hechos a mano). Se busca por nombre ("google-chrome.png", "Chrome.ico"…); lo que no esté usa el ícono de Windows.

**Tema Vidrio** (Preferencias → General → Apariencia → Vidrio): estilo vidrio del iPhone en todo — paneles, menús, Dock, barra, Launchpad y la isla — con superficies muy transparentes y un brillo blanco en el borde.

**Arreglos**
- "Transparencia del fondo" (y otros nombres largos) ya no se cortan en Preferencias: la columna del nombre se adapta al texto.

## 0.4.2 — 22/11/2026
Pedidos :
- **Ocultar apps del Launchpad**: clic derecho → "Ocultar del Launchpad". Abajo a la derecha aparece "Mostrar apps ocultas (N)": las muestra atenuadas y desde ahí se pueden "Dejar de ocultar". Se guardan en settings.json (`LaunchpadHidden`).
- **Nuevo modo de barra superior "Gota"** (Preferencias → Barra superior → Tipo): como la isla, pero pegada al borde de arriba, con curvas que la unen al borde como una gota, y del mismo tamaño dinámico (crece con los menús, los avisos y los cajones).
- **Centro de control con botones enteros**: Wi-Fi, Bluetooth, Modo avión, Modo oscuro, Concentración, Configuración y Preferencias se activan tocando toda la fila (ícono y texto), no solo el circulito. También en el cajón de la isla y la gota.
- Error de compilación de la 0.4.1 en Preferencias (tipo del contenido de las pestañas) corregido.

## 0.4.1 — 22/11/2026
Pedidos  después de probar la 0.4.0 (registro de su PC revisado):
- **Ventanas que "querían acomodarse y no podían"**: el registro mostraba que McBar y el Explorador se peleaban por el área de trabajo cada pocos minutos. Ahora las correcciones de McBar son silenciosas (no avisan a todas las ventanas, así nada se sacude ni el Explorador reacciona) y, si la pelea sigue, McBar deja de corregir hasta que cambie algo (monitores, Preferencias o reinicio del Explorador).
- **Rendimiento**:
  - El Dock flotante tenía una sombra con efecto (DropShadowEffect + caché) que se recalculaba en cada cuadro de la lupa: ahora es una sombra dibujada, sin costo.
  - El Dock ya no cambia su forma en cada cuadro mientras el mouse está encima.
  - El Launchpad usa ventana rápida (antes era una ventana "en capas" de pantalla completa: Windows copiaba toda la pantalla en cada cuadro).
  - La ventana de la isla vuelve a medir 300 de alto y solo crece mientras un cajón lo necesita.
- **Dock**:
  - El fondo crece con la lupa como en macOS: los íconos ya no se salen.
  - "Vidrio dibujado por McBar" en lugar del desenfoque de Windows: esquinas suaves, sin bordes dentados ni cortes de la sombra. El desenfoque sigue como opción en Preferencias → Dock.
  - La forma de la ventana ya no recorta las esquinas (Windows no las suaviza): las dibuja WPF.
- **Papelera que desaparecía**: para quitar o cerrar un ícono arrastrándolo hay que mantenerlo afuera un momento (se ve el cartel), así no se pierde por un tirón sin querer. Si la Papelera y Descargas no estaban, vuelven solas al actualizar; también hay un botón en Preferencias → Dock para volver a ponerlas.
- **Clima propio**: tocar el clima de la barra o de la isla abre un widget con el tiempo de ahora, sensación térmica, humedad, viento, las próximas 24 horas y los próximos 7 días (con barrita de mínima/máxima y probabilidad de lluvia). Datos de Open-Meteo, nada de Windows.
- **Isla con estilo Vidrio**: dibujaba un cuadrado oscuro enorme (el desenfoque de Windows no respeta la forma de la ventana). Ahora es vidrio dibujado por McBar.
- **Launchpad muy transparente**: la escala de transparencia ahora va de casi opaco (0) a casi nada (100), pareja; con desenfoque el velo va a la mitad.
- **Preferencias en pestañas**: secciones a la izquierda (Dock, Barra superior, Isla dinámica, Notificaciones, Launchpad, Bandeja, General, Widgets) y su contenido a la derecha; recuerda la última abierta.

## 0.4.0 — 22/11/2026
Pedidos de Pedido: fondo del Launchpad más transparente, carpetas, y dejar de usar el panel lateral de notificaciones de Windows. Más los errores vistos en su video del 22/11 (15:06).

**Nuevo**
- **Centro de notificaciones propio**: las notificaciones de Windows se guardan en McBar (hasta 60, agrupadas por app, con "hace 5 min"). Con la isla se abre como cajón desde la píldora (clic en la hora, o en la píldora si hay sin leer: aparece un globito con la cantidad). Con la barra de menú, el reloj muestra un puntito azul y abre el panel de la derecha con las notificaciones arriba de los widgets.
- **Win+N y Win+A** abren el centro de notificaciones y el Centro de control de McBar en vez de los paneles de Windows (Preferencias → Notificaciones; se puede apagar).
- **Ocultar los avisos de Windows** (experimental): el cartelito de Windows se esconde apenas McBar lo leyó.
- **Launchpad**: transparencia del fondo regulable (0–100) y desenfoque que se puede apagar (Preferencias → Launchpad).
- **Carpetas en el Launchpad**: arrastrar una app sobre otra crea una carpeta; sobre una carpeta, la agrega. Clic abre la carpeta con el nombre editable; arrastrar una app fuera del recuadro la saca. Clic derecho: Agregar a carpeta, Nueva carpeta, Sacar de la carpeta, Renombrar, Deshacer carpeta. La búsqueda encuentra también las apps de adentro de las carpetas. Se guardan en settings.json.
- **Arrastrar para cerrar**: una app abierta que no está fijada en el Dock se puede arrastrar hacia arriba; aparece "Cerrar app" y al soltarla se cierra con la nubecita (se les pide cerrar a sus ventanas, como "Salir"). Si la app pregunta algo (por ejemplo, guardar cambios) y no se cierra, su ícono vuelve a aparecer.
- **Cada ícono de la isla abre lo suyo**: Wi-Fi, sonido y batería despliegan su propio cajón (antes los tres abrían el Centro de control).

**Arreglos (video del 22/11)**
- **Dock: íconos agrandados cortados** arriba y a los costados. La forma de la ventana se recalculaba cuadro a cuadro y Windows la aplicaba antes de dibujar el contenido nuevo. Ahora, mientras el mouse está encima, la zona es amplia y fija; vuelve a ser solo la barra cuando todo queda quieto. Además hay más lugar arriba para la etiqueta con el nombre.
- **Cajón de la isla cortado y con esquinas cuadradas**: la ventana de la isla medía 300 de alto y el Centro de control no entraba. Ahora mide lo necesario y el cajón se vuelve a medir cuando termina de armarse.
- **Panel de widgets con un hueco vacío abajo**: ahora mide lo que su contenido.
- **Launchpad**: el buscador quedaba debajo de la isla; ahora está más abajo.
- Avisos de compilación en MediaWatcher.cs (llamada sin await) resueltos.
- Error de compilación CS0051 (App.ToggleIslandDrawer era público y usaba un tipo interno): ahora es `internal`.

## 0.3.3 — 22/11/2026
- **Animaciones lentas**: el Dock y la isla ahora son ventanas comunes, aceleradas por la tarjeta de video, con fondo transparente (vidrio de DWM) y forma recortada. Antes eran ventanas "en capas", que Windows copia enteras en cada cuadro de animación. Fuera de la forma (barra, íconos, píldora) los clics pasan a las ventanas de atrás. Si en alguna PC se ven con fondo negro: Preferencias → "Animaciones rápidas" apagado vuelve al modo anterior.
- **Ventanas "locas" con la ocultación automática**: McBar y el Explorador se peleaban por el área de trabajo y cada corrección reacomodaba todas las ventanas maximizadas. Ahora se espera 1,5 s antes de revisar, se revisa cada ~10 s y, si el Explorador la cambia 3 veces en 30 s, McBar deja de corregirla por 3 minutos (queda anotado en el registro).
- Se anota en el registro si Windows no acepta poner su barra en "ocultar automáticamente".

## 0.3.2 — 22/11/2026
Pedidos  después de probar la isla (video del 22/11):
- **Se trababa todo**: los íconos de bandeja que pone el propio Windows (volumen, red) ya no se muestran ni se tocan. Tocarlos abría paneles de Windows anclados a su barra escondida, que quedaban invisibles y se quedaban con el mouse.
- **Volumen repetido**: era el ícono de volumen de Windows en la bandeja; queda solo el de McBar.
- **Reloj de la píldora más grande** (y tamaño configurable).
- **Cajón**: en modo isla, el Centro de control (Wi-Fi, Bluetooth, modo oscuro, brillo, sonido) se despliega desde la píldora como un cajón. También lo abren los botones de Wi-Fi, volumen y batería de la isla.
- **Apariencia de la isla** (Preferencias → Isla dinámica): estilo Negro, Grafito, Vidrio (con desenfoque) o Color; tamaño Chica/Normal/Grande; día junto a la hora; borde brillante.
- **Esquinas del Dock**: el desenfoque detrás de la barra se veía con esquinas cuadradas. Ahora es una ventana común con recorte redondeado. Nueva opción para apagar el desenfoque.
- **Varios monitores** (revisión completa):
  - La pantalla completa se detecta en todos los monitores (antes solo en el de la ventana con foco: un video en el monitor 2 volvía a tener barras si trabajabas en el 1).
  - Los avisos de la isla salen solo en el monitor donde estás trabajando.
  - Los paneles usan los datos actuales del monitor.
  - Al enchufar/desenchufar un monitor se vuelve a revisar a los 2 segundos.
  - Nueva opción: cada Dock muestra solo las apps abiertas en su monitor.
- **Barra de Windows al vaciar la papelera**: después de vaciar la papelera, borrar archivos o reiniciarse el Explorador, McBar la vigila cada 100 ms unos segundos para que casi no se vea. También cuando aparece sola.
- El control de brillo (WMI) se inicia en segundo plano (en PCs de escritorio podía demorar el arranque).

## 0.3.1 — 22/11/2026
Arreglos después de probar la 0.2 en la PC :
- **Lentitud**: el bucle de animación del Dock tenía un error que se repetía (registro: "Index was out of range" en DockWindow.Step). Ahora trabaja sobre una copia fija de la lista en cada cuadro y, si algo falla, se detiene en vez de repetir el error.
- **Lentitud**: la bandeja propia ahora corre en su propio hilo; antes cada mensaje de cada app (y su reenvío al Explorador) frenaba la interfaz.
- **Lentitud**: la detección de pantalla completa ya no escucha cada movimiento de la ventana activa (despertaba a McBar con cada movimiento del mouse); ahora se revisa al cambiar el foco y una vez por segundo.
- **Animación al quitar del Dock**: ahora se ve una nubecita de humo donde se suelta el ícono.
- **Barra superior que se escondía**: una ventana maximizada ya no cuenta como "pantalla completa". Además la barra, la isla y el Dock se vuelven a poner arriba de todo cada pocos segundos.
- **Barra de Windows que aparecía sola**: un vigilante liviano (cada 0,7 s) la vuelve a esconder y mantiene la bandeja propia primera.
- **Launchpad con páginas vacías**: se dibuja solo la página visible con tarjetas simples (sin efectos), con animación al pasar de página.

## 0.3.0 — 22/11/2026
- Isla dinámica estilo iPhone como alternativa a la barra de menú (Preferencias → Barra superior → Tipo).
  - Reposo con la hora; expandida con menús, bandeja y estado; actividades de volumen, brillo, batería, música y notificaciones; reproductor con controles.
- El contenido de la barra de menú pasó a un componente compartido (MenuBarContent) que usan la barra y la isla.
- Los avisos del Explorador (TaskbarCreated, cambios de área de trabajo) ahora los recibe una ventana oculta, así funcionan con barra o con isla.
- El proyecto apunta a Windows 10 (net8.0-windows10.0.19041.0) para usar los controles multimedia y las notificaciones de Windows.

## 0.2.0 — 22/11/2026
Arreglos:
- Se libera el espacio que Windows guardaba para su barra de tareas (franja negra abajo): McBar fija el área de trabajo de cada monitor.
- Las barras ya no dejan de funcionar al minimizar: se reemplazó el aviso de "pantalla completa" de Windows (daba falsos positivos) por una detección propia, por monitor.
- El menú del clic derecho ya no achica el ícono ni queda pegado.
- Launchpad: carga más confiable de la lista de apps (y plan B con el menú Inicio).

Nuevo:
- Varios monitores (barra y Dock en cada uno, configurable).
- Animaciones más fluidas (todo con transformaciones de la tarjeta de video).
- Desenfoque real detrás del Dock, el Centro de control y los Widgets; más transparencia en general.
- Fondo del Dock quieto o que se estira (opción).
- Estilos del Dock: Clásico, Flotante, Ancho completo.
- Animación de minimizar/restaurar hacia el ícono del Dock.
- Quitar arrastrando con etiqueta "Quitar del Dock" y nubecita.
- Papelera y Descargas se pueden sacar; se pueden agregar carpetas y archivos al lado derecho.
- Clima en la barra de menú con íconos dibujados que cambian con el clima y de día/noche (animados en el panel de Widgets).
- Bandeja del sistema propia: los íconos de las apps en la barra de McBar.

## 0.1.0 — 17/11/2026
Primera versión de McBar (creado por Londero):
- Dock estilo macOS con ampliación, rebote, indicadores, Descargas, Papelera, arrastrar y soltar, ocultación automática.
- Barra de menú superior con menús, estado del sistema y reloj.
- Centro de control, Widgets, Launchpad y Preferencias.
- Oculta y restaura la barra de tareas de Windows de forma segura.
- Diseñado para bajo consumo (por eventos, sin bucles en reposo).
