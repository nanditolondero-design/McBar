# Pruebas de McBar

## Automáticas (se corren solas en GitHub antes de compilar)
`tests/McBar.Tests`:
- `MagnifierTests` — ampliación (simetría, separadores, ancla bajo el mouse, centrado), acercamiento suave y rebote.
- `IdentityAndCatalogTests` — claves de apps (.exe, Store, carpetas conocidas, accesos directos) y filtro del Launchpad.
- `SettingsAndWeatherTests` — guardar/leer/corregir ajustes, códigos de clima, lectura de la respuesta de Open-Meteo.
- `Stage3Tests` — avisos de batería de la isla, modo de barra y posición estimada de la música.
- `Stage2Tests` — área de trabajo, detección de pantalla completa, lectura de mensajes de bandeja, tipo de ícono del clima, lado derecho del Dock.

Para correrlas a mano en Windows: `dotnet test tests/McBar.Tests/McBar.Tests.csproj`

## Manuales (para QA)
Marcar en Windows 10 y en Windows 11, con escala 100 % y 125/150 %.

### Arranque y salida
- [ ] Al abrir McBar.exe desaparece la barra de Windows y aparecen Dock y barra de menú.
- [ ] Una ventana maximizada no queda tapada ni por la barra de arriba ni por el Dock.
- [ ] Menú de McBar → Salir: vuelve la barra de Windows como estaba (incluido si antes estaba en "ocultar automáticamente").
- [ ] Cerrar McBar desde el Administrador de tareas y ejecutar `McBar.exe --restaurar`: vuelve la barra.
- [ ] Reiniciar el Explorador (Administrador de tareas → Explorador de Windows → Reiniciar): McBar sigue funcionando y la barra de Windows se vuelve a ocultar.
- [ ] Abrir McBar dos veces: no se abre una segunda copia.

### Dock
- [ ] Pasar el mouse: los íconos se agrandan suavemente; el ícono bajo el cursor no "se escapa".
- [ ] Aparece el nombre arriba del ícono.
- [ ] Abrir una app fijada: rebota y aparece el puntito al abrirse.
- [ ] Una app no fijada aparece a la derecha (antes del separador) al abrirse y desaparece al cerrarla.
- [ ] Clic en una app abierta la trae al frente (y la restaura si estaba minimizada).
- [ ] Clic derecho → lista de ventanas, Mantener en el Dock, Mostrar en el Explorador, Nueva ventana, Ocultar, Salir.
- [ ] Arrastrar un ícono fijado de lugar: se reordena y queda así al reiniciar McBar.
- [ ] Arrastrar un ícono hacia arriba y soltar: se quita (si la app estaba abierta queda como no fijada).
- [ ] Soltar un .exe / acceso directo / carpeta sobre el Dock: queda fijado.
- [ ] Soltar archivos sobre la Papelera: van a la papelera. Clic derecho → Vaciar (pide confirmación).
- [ ] Descargas: muestra los últimos archivos; clic abre el archivo.
- [ ] Ocultación automática: el Dock baja al sacar el mouse y sube al tocar el borde inferior.
- [ ] Con un video en pantalla completa, el Dock y la barra se esconden y vuelven al salir.
- [ ] Hacer clic en el escritorio NO esconde el Dock.

### Barra de menú
- [ ] El nombre en negrita cambia con la app activa.
- [ ] Edición → Copiar / Pegar funciona en el Bloc de notas y en el navegador.
- [ ] Ventana → Minimizar / Zoom / Mover a la izquierda funcionan sobre la app activa.
- [ ] Reloj con día y hora correctos; cambia de minuto a tiempo.
- [ ] Batería (en notebooks): porcentaje, rayito al cargar, rojo con 20 % o menos.
- [ ] Volumen: el deslizador cambia el volumen de Windows; ícono de silencio en 0.
- [ ] Botón ⌃: muestra la barra de Windows para usar la bandeja y se vuelve a esconder al terminar.

### Paneles
- [ ] Centro de control: modo oscuro cambia Windows y McBar (si el tema es "Automática"); brillo en notebooks; sonido.
- [ ] Widgets: calendario (con meses anteriores/siguientes), clima de la ciudad elegida, sistema actualizándose, notas que se guardan.
- [ ] Launchpad: aparecen las apps (de escritorio y de la Store), búsqueda, páginas con rueda y puntitos, Esc cierra, clic derecho → Agregar al Dock.
- [ ] Los paneles se cierran al hacer clic afuera, y tocar de nuevo el botón los cierra.
- [ ] Preferencias: cada cambio se aplica al instante.

### Etapa 2
- [ ] Ya no queda la franja negra abajo: una ventana maximizada llega hasta el Dock (o hasta abajo de todo con ocultación automática).
- [ ] Con dos monitores: barra y Dock en los dos; maximizar en cada uno respeta su barra y su Dock.
- [ ] Minimizar una app (con el botón o con clic en el Dock): la ventana vuela hacia su ícono y el Dock/barra siguen funcionando.
- [ ] Restaurar desde el Dock: la ventana sale desde el ícono.
- [ ] Video en pantalla completa en un monitor: se esconden barra y Dock solo en ese monitor.
- [ ] Clic derecho en un ícono: el ícono NO se achica; clic en otra app: el menú se cierra siempre.
- [ ] Pasar el mouse por el Dock: el fondo queda quieto (con la opción "El fondo se estira" apagada) y la animación es fluida.
- [ ] Estilos Clásico / Flotante / Ancho completo (clic derecho en el fondo del Dock → Estilo).
- [ ] Arrastrar un ícono hacia arriba: aparece "Quitar del Dock"; al soltar, nubecita y desaparece.
- [ ] Sacar Papelera y Descargas; volver a ponerlas con clic derecho en el fondo → Agregar al Dock.
- [ ] Soltar una carpeta en el Dock: aparece a la derecha; clic muestra su contenido.
- [ ] Clima en la barra: ícono acorde al clima (y luna de noche); en Widgets el ícono se anima.
- [ ] Launchpad: aparecen las apps (primero dice "Cargando apps…"), fondo desenfocado, nombres con sombra, páginas fluidas.
- [ ] Centro de control y Widgets con desenfoque detrás.
- [ ] Bandeja: aparecen los íconos de WhatsApp, antivirus, Steam, etc.; clic izquierdo abre la app; clic derecho muestra su menú; doble clic funciona.
- [ ] Preferencias → Bandeja: apagar un ícono lo manda al menú ⌃; "blanco y negro" cambia los íconos.
- [ ] Salir de McBar: la barra de Windows vuelve con todos sus íconos de bandeja.

### Etapa 3 — Isla dinámica (Preferencias → Barra superior → Tipo: Isla dinámica)
- [ ] Desaparece la barra de menú y aparece la isla negra arriba al centro con la hora.
- [ ] Las ventanas maximizadas empiezan debajo de la isla (con "Dejar lugar arriba" activado).
- [ ] Pasar el mouse: se agranda con animación y muestra menús, bandeja, clima, batería, red, volumen, búsqueda, Centro de control y reloj; todo funciona igual que en la barra.
- [ ] Abrir un menú desde la isla: la isla no se cierra hasta cerrar el menú.
- [ ] Sacar el mouse: vuelve a la píldora chica.
- [ ] Subir/bajar el volumen con el teclado o el mezclador de Windows: la isla muestra la barrita de volumen.
- [ ] Notebook: cambiar el brillo muestra la barrita amarilla; enchufar/desenchufar muestra "Cargando"/"Usando la batería".
- [ ] Reproducir algo en Spotify o YouTube: aparece la tapa y el ecualizador en reposo; al cambiar de tema se muestra el tema nuevo.
- [ ] Tocar la isla mientras suena algo: reproductor con progreso; anterior/pausa/siguiente funcionan.
- [ ] Llega un mensaje de WhatsApp/mail: se muestra en la isla. (Anotar qué dice Preferencias en "Notificaciones:".)
- [ ] Volver a "Barra de menú": vuelve la barra normal.

### Versión 0.3.1
- [ ] La app responde rápido (Dock, barra y menús) aun con WhatsApp, antivirus, Steam, etc. abiertos.
- [ ] `%AppData%\McBar\mcbar.log` no tiene errores "Index was out of range".
- [ ] Soltar un ícono arrastrado hacia arriba: nubecita de humo.
- [ ] Con una ventana maximizada (Chrome, Explorador) la barra superior sigue visible.
- [ ] La barra de Windows no aparece sola (si asoma, desaparece en menos de un segundo).
- [ ] Launchpad: se ven las apps en la primera página y en las siguientes (rueda del mouse o puntitos).

### Versión 0.3.2
- [ ] Isla: no aparece el ícono de volumen de Windows (solo el de McBar) y nada se traba al tocar los íconos.
- [ ] Isla: el reloj se ve grande; Preferencias → Isla dinámica → Tamaño/Estilo/Día/Borde cambian la píldora al instante.
- [ ] Isla: tocar Centro de control, Wi-Fi, volumen o batería despliega el cajón con los atajos; sacar el mouse lo pliega.
- [ ] Estilo Vidrio: la píldora se ve translúcida con desenfoque y bordes redondeados prolijos.
- [ ] Dock: el desenfoque de atrás tiene las esquinas redondeadas (sin esquinas cuadradas).
- [ ] Dos monitores: video en pantalla completa en el monitor 2 mientras se trabaja en el 1 → el monitor 2 sigue sin barras.
- [ ] Dos monitores: subir el volumen → el aviso sale solo en la isla del monitor donde está la ventana activa.
- [ ] Dos monitores: "Cada Dock muestra solo las apps abiertas en su monitor" → mover una ventana de monitor la pasa de Dock en ~2 s.
- [ ] Desenchufar y volver a enchufar un monitor: barras y Docks se rehacen bien.
- [ ] Vaciar la papelera desde el Dock: la barra de Windows no aparece (o apenas un instante).

### Versión 0.3.3
- [ ] Pasar el mouse por el Dock y abrir/cerrar la isla: animaciones fluidas.
- [ ] El Dock y la isla NO se ven con fondo negro (si pasa: anotar Windows/placa de video y apagar "Animaciones rápidas").
- [ ] Se puede hacer clic en las ventanas que están al lado y arriba del Dock y alrededor de la isla.
- [ ] Activar "Ocultar y mostrar el Dock automáticamente": las ventanas maximizadas se acomodan una sola vez y quedan quietas.
- [ ] Revisar `mcbar.log`: si aparece "El Explorador sigue cambiando el área de trabajo" o "Windows no aceptó poner su barra en ocultar automáticamente", avisar.

### Versión 0.4.0
Dock (arreglo del video):
- [ ] Pasar el mouse de punta a punta por el Dock: los íconos agrandados se ven enteros (arriba y a los costados), igual que la Papelera y el Launchpad en las puntas.
- [ ] La etiqueta con el nombre se ve completa.
- [ ] Al sacar el mouse, vuelve a poder hacerse clic en las ventanas de arriba del Dock.
- [ ] Abrir el Bloc de notas (sin fijar), arrastrar su ícono hacia arriba: dice "Cerrar app"; al soltar, nubecita y se cierra. Con texto sin guardar: pregunta y el ícono vuelve.
- [ ] Una app fijada arrastrada afuera solo se quita del Dock (no se cierra).
Isla:
- [ ] Clic en Wi-Fi, en volumen y en batería: cada uno abre su propio cajón (no el Centro de control).
- [ ] Botón del Centro de control: el cajón se ve completo (sonido, brillo, música) y con las esquinas de abajo redondeadas.
Notificaciones:
- [ ] Mandarse un mensaje de WhatsApp: aparece en la isla y queda en el cajón de notificaciones (clic en la hora) agrupado por app.
- [ ] Con barra de menú: el reloj muestra el puntito azul y el panel tiene las notificaciones arriba de los widgets, sin hueco vacío abajo.
- [ ] Win+N abre las notificaciones de McBar y Win+A el Centro de control; al soltar Windows no se abre el menú Inicio.
- [ ] Con "Ocultar los avisos de Windows": el cartelito de Windows desaparece enseguida y la notificación igual queda en McBar.
- [ ] En Preferencias → Notificaciones se ve qué método usa (lector oficial o accesibilidad).
Launchpad:
- [ ] Preferencias → Launchpad → Transparencia en 100: se ve el escritorio casi limpio; en 0: bien oscuro. Desenfoque apagado: sin desenfoque.
- [ ] El buscador no queda tapado por la isla.
- [ ] Arrastrar Word sobre Excel: se crea "Carpeta" con las dos. Arrastrar PowerPoint sobre la carpeta: se agrega.
- [ ] Clic en la carpeta: se abre; cambiar el nombre y apretar Enter; cerrar y volver a abrir el Launchpad: sigue igual.
- [ ] Arrastrar una app fuera del recuadro de la carpeta: sale. Al vaciarla, la carpeta desaparece.
- [ ] Clic derecho en una app: Agregar a carpeta / Nueva carpeta / Sacar de la carpeta. En una carpeta: Renombrar / Deshacer carpeta.
- [ ] Buscar una app que está dentro de una carpeta: aparece.

### Versión 0.4.1
- [ ] Usar la PC un rato con ventanas maximizadas: no se sacuden ni "intentan acomodarse". En `mcbar.log` puede aparecer una vez "deja de corregirla hasta que cambie algo".
- [ ] Dock: pasar el mouse de punta a punta: el fondo crece suave con los íconos y nada se corta; esquinas redondeadas lisas, sin bordes dentados ni marcos.
- [ ] Dock: la lupa se siente fluida (comparar con la 0.4.0).
- [ ] Arrastrar la Papelera hacia arriba y soltarla enseguida: NO se quita. Mantenerla afuera medio segundo y soltar: se quita. Preferencias → Dock → "Volver a poner la Papelera y Descargas": vuelven.
- [ ] Tocar el clima (barra o isla): widget con ahora, 24 horas (rueda del mouse para moverlas) y 7 días.
- [ ] Isla con estilo Vidrio: solo la píldora translúcida, sin cuadrado oscuro alrededor.
- [ ] Launchpad: abrir/cerrar fluido; Transparencia en 0 = casi opaco, en 100 = casi transparente.
- [ ] Preferencias: pestañas a la izquierda; al cerrar y volver a abrir, queda en la última.

### Versión 0.4.2
- [ ] Launchpad: clic derecho en una app → "Ocultar del Launchpad": desaparece y abajo a la derecha aparece "Mostrar apps ocultas (1)". Tocándolo se ve atenuada; clic derecho → "Dejar de ocultar".
- [ ] Preferencias → Barra superior → Tipo: "Gota": la píldora queda pegada al borde de arriba con curvas suaves a los costados; se agranda con el mouse, los avisos y los cajones.
- [ ] Gota con estilo Vidrio y con Borde brillante: se ve bien, sin cuadrados.
- [ ] Centro de control: tocar el texto "Bluetooth" (no el círculo) abre la configuración; tocar "Modo oscuro" cambia el tema.

### Versión 0.4.3
Launchpad:
- [ ] Ctrl+clic en 3 apps: se marcan con ✓ y abajo aparece la barra; "Ocultar" las esconde a las 3. "Mostrar lo oculto" las muestra atenuadas.
- [ ] Buscar una app oculta: aparece atenuada.
- [ ] Clic derecho en una carpeta → "Ocultar carpeta".
- [ ] Arrastrar una carpeta al borde de una app: rayita blanca y se mueve ahí. Cerrar y abrir el Launchpad: el orden sigue.
- [ ] Arrastrar una app al centro de otra: carpeta nueva (como antes).
- [ ] Pasar el mouse: el ícono crece suave.
- [ ] Clic derecho → Desinstalar… en una app de la Tienda (abre su página en Configuración) y en una de escritorio (abre su desinstalador).
- [ ] Arrastrar una app hacia abajo: el Launchpad se esconde; soltarla en el Dock la fija; soltar otra en el escritorio crea un acceso directo.
Barra:
- [ ] Minimizar todo (o clic en el escritorio): desaparecen los menús de la app; al elegir una ventana vuelven.
- [ ] Video de YouTube en pantalla completa (Chrome maximizado): la píldora y el Dock se ocultan; al salir vuelven.
- [ ] Quien tenía "Gota": ahora es isla.
Dock:
- [ ] Estilo "Barra": barra ancha flotante, sin lupa, rayita debajo de las apps abiertas, resaltado al pasar el mouse.
- [ ] Estilo "Solo íconos": sin fondo.
- [ ] Con desenfoque: el fondo no se estira y no se ven esquinas cuadradas.
- [ ] Paquete de íconos: elegir una carpeta con chrome.png → el ícono de Chrome cambia en el Dock y el Launchpad; "Usar los de Windows" vuelve atrás.
Tema:
- [ ] Apariencia → Vidrio: paneles, menús, Dock, barra e isla transparentes con brillo en el borde.
- [ ] Preferencias → Launchpad: "Transparencia del fondo" se lee completo.

### Versión 0.4.4
- [ ] Isla: minimizar todo y pasar el mouse por la isla: un solo renglón con el logo de McBar a la derecha. Elegir una ventana: vuelven las dos filas con el nombre de la app y sus menús.

### Versión 0.5.0 (instalador)
- [ ] Abrir McBar.exe desde Descargas: aparece el instalador (vidrio, ícono flotando, versión 0.5.0).
- [ ] Instalar con todo marcado: progreso animado, "¡Listo!", "Abrir McBar" abre la copia de `%LocalAppData%\Programs\McBar`.
- [ ] Menú Inicio y escritorio: acceso directo "McBar" con su ícono.
- [ ] Configuración → Aplicaciones instaladas: aparece McBar 0.5.0,  Londero.
- [ ] El Dock trae las apps que estaban fijadas en la barra de Windows.
- [ ] Reiniciar la PC: McBar arranca solo y la barra de Windows no aparece antes.
- [ ] Abrir de nuevo el mismo McBar.exe de Descargas: abre la instalada (no vuelve a instalar).
- [ ] Con una versión más nueva: ofrece "Actualizar", cierra la vieja y mantiene los ajustes.
- [ ] "Probar sin instalar": funciona y al abrirlo otra vez no pregunta.
- [ ] Desinstalar desde Aplicaciones instaladas: confirma, la barra de Windows vuelve, desaparecen los accesos directos y la carpeta; `%AppData%\McBar` sigue.

### Versión 0.6.0
- [ ] Apretar y soltar la tecla Windows: se abre el Launchpad (no Inicio). Otra vez: se cierra.
- [ ] Win+E abre el Explorador, Win+D muestra el escritorio, Win+L bloquea (siguen andando).
- [ ] Win+S: buscador. "chro" → Chrome; "12*3+4" → = 40 (Enter lo copia); "wifi" → Wi-Fi y red; el nombre de un archivo del Escritorio → aparece (Ctrl+Enter lo muestra en su carpeta); última opción "Buscar … en la web".
- [ ] La lupa de la barra y la de la isla abren el buscador.
- [ ] Teclas de volumen (o las del teclado multimedia): en modo isla se ve en la isla; en modo barra aparece el cartel de vidrio abajo al centro. No aparece el de Windows. Silencio: ícono tachado.
- [ ] Preferencias → Teclado: apagar cada atajo vuelve al comportamiento de Windows.

### Versión 0.7.0
- [ ] Ícono de Wi-Fi (barra y isla): lista de redes con señal y candado. Conectarse a una red guardada; a una nueva (pide contraseña; con una mala avisa); desconectarse. Apagar/prender el Wi-Fi con el interruptor.
- [ ] Centro de control → Wi-Fi y → Bluetooth: abren los paneles de McBar.
- [ ] Bluetooth: se ven los dispositivos vinculados; auriculares: clic conecta / clic desconecta (puede tardar unos segundos). Interruptor apaga/prende el Bluetooth.
- [ ] Ícono de volumen: volumen, salidas y entradas; elegir los auriculares → el sonido pasa ahí y queda tildado. La isla sigue mostrando el volumen del dispositivo nuevo.

### Versión 0.8.0
- [ ] Dock: dejar el mouse sobre Chrome con 2 ventanas → aparecen 2 miniaturas en vivo (un video se ve moviéndose). Clic en una → va a esa ventana. ✕ → la cierra. Sacar el mouse → se va.
- [ ] Alt+Tab: aparece la fila de íconos con la app anterior elegida; Tab avanza, Mayús+Tab vuelve, flechas también; soltar Alt va a esa app; Esc cancela. No se abre el menú de la app al soltar Alt. No aparece el Alt+Tab de Windows.
- [ ] Win+Tab: todas las ventanas de la pantalla en grilla con miniaturas; clic/Enter va; Esc sale. Con varios monitores, muestra las del monitor activo.
- [ ] Preferencias → Teclado: apagar Alt+Tab / Win+Tab devuelve los de Windows.

### Versión 0.9.0
- [ ] Preferencias → Diagnóstico: se ve el consumo (se actualiza cada 2 segundos) y la versión 0.9.0; "Abrir informes de errores" abre la carpeta.
- [ ] Dejar McBar abierto 30 minutos: en `mcbar.log` aparecen líneas "Consumo: …" cada 10 minutos (si la memoria sube sin parar, avisar).
- [ ] (Prueba de error, opcional) Cerrar McBar desde el Administrador de tareas → "Finalizar tarea" no cuenta como error; un cierre por error real deja un informe, la barra de Windows vuelve y McBar se reabre solo.

### Versión 1.0.0
- [ ] Preferencias → Esquinas activas: poner "Launchpad" arriba a la derecha; llevar el mouse a esa esquina → se abre. Con un video en pantalla completa → no.
- [ ] Menú Ventana → Mover y cambiar tamaño → Mitad izquierda: la ventana queda justa a la izquierda con un margen chico. "Volver al tamaño anterior" la deja como estaba.
- [ ] Ctrl+Alt+→ / ← / ↑ / ↓, Ctrl+Alt+U/I/J/K, Ctrl+Alt+Enter, Ctrl+Alt+C, Ctrl+Alt+Retroceso.
- [ ] Escribir "@" con AltGr+Q (o el que use tu teclado) sigue funcionando.
- [ ] Win+Tab: arriba la franja de escritorios; "+" crea uno; clic en otro pasa a ese.
- [ ] Explorador: elegir una foto y apretar Espacio → vista previa; Espacio cierra. Probar video, PDF, .txt y una carpeta. Renombrar un archivo (F2) y escribir con espacios → no abre Quick Look.

### Versión 1.1.0
- [ ] Preferencias → Widgets → "+ Reloj", "+ Calendario", "+ Recordatorios": aparecen arriba a la derecha, detrás de las ventanas. Arrastrarlos; cerrar y abrir McBar: siguen ahí. Clic derecho → Quitar del escritorio.
- [ ] Calendarios: pegar la dirección iCal de Google → "Guardar y actualizar" → dice cuántos eventos; el widget muestra puntitos y "Próximos eventos".
- [ ] Crear en Google un evento dentro de 15 min → a los 10 min antes llega el aviso (puede tardar hasta 15 min en bajarse).
- [ ] Recordatorios: escribir "probar en 1 min" + Enter → al minuto llega la notificación. "comprar pan mañana 18:00" muestra "mañana 18:00". Tocar el círculo lo marca hecho.

### Versión 1.2.0
- [ ] Con la isla: Win+S y escribir "temporizador 1" + Enter → la isla muestra "0:59", "0:58"… y se ensancha. Al llegar a 0: notificación "¡Terminó el temporizador!" y suenan tres avisos; la isla vuelve a su ancho.
- [ ] Tocar la isla con el temporizador andando → se abre el panel "Temporizador": Pausar (se queda quieto), Seguir, Cancelar.
- [ ] En el panel: escribir "1:30" en el cuadro + Enter → arranca de 1:30. Atajos 1/5/10/25 min.
- [ ] Cronómetro: Iniciar → corre con décimas; Pausar; Reiniciar vuelve a 0.
- [ ] Con la barra de menú (no isla): aparece el chip al lado del clima; clic → abre el panel.
- [ ] Abrir la cámara de Windows → puntito verde; pasar el mouse dice "Cámara: WindowsCamera". Una llamada en Zoom/Meet → naranja. Al cerrar, desaparecen (hasta 2 s).
- [ ] Bajar un archivo grande con Chrome → la isla muestra los MB que van; el panel muestra velocidad. Al terminar: "Descarga completa" con el nombre.
- [ ] Apagar los tres interruptores en Preferencias → Isla dinámica → no se muestra nada de esto.

### Versión 1.9.33
- [ ] Tocar (clic izquierdo) los íconos importados (NVIDIA, Defender, MagnAir) → abren la app / su panel.
- [ ] Clic derecho → muestran su menú.
- [ ] Que WhatsApp (que se registra normal) siga funcionando y sin doble apertura.

### Versión 1.9.32
- [ ] Con NVIDIA / Seguridad de Windows (Defender) corriendo, abrir McBar → esos íconos ahora aparecen en la barra (puede tardar hasta ~10 s). En el log: "Bandeja: importado de Windows …".
- [ ] Abrir MagnAIR (u otra app ya abierta) → su ícono aparece.
- [ ] Revisar que no queden íconos duplicados cuando una app sí se re-registra.

### Versión 1.9.31
- [ ] Con el ayudante activado, tocar un ícono de app que corre como administrador → abre la app / muestra el menú, y al frente.
- [ ] Apretar muchas veces seguidas un ícono de app-administrador → McBar NO se cuelga.

### Versión 1.9.30
- [ ] Maximizar varias ventanas (Explorador, navegador, etc.) → usan toda la pantalla, sin hueco abajo y sin el salto/reacomodo raro.
- [ ] Si aparece el hueco abajo, en el registro debería figurar "La barra de Windows había dejado de auto-ocultarse; McBar se lo volvió a poner" y corregirse solo.
- [ ] Prender/apagar varias veces "Permitir abrir íconos de apps que corren como administrador" → el registro ya no se llena de "Todas las instancias de canalización están en uso".

### Versión 1.9.29
- [ ] Preferencias → Bandeja del sistema → prender "Permitir abrir íconos de apps que corren como administrador (pide permiso una sola vez)". Windows pide permiso **una vez** (para crear la tarea). Después, tocar un ícono que corre como admin (ej. NVIDIA) → abre la app / muestra el menú. En el log: "Ayudante del systray: conectado".
- [ ] **Reiniciar la PC** con la opción prendida → el ayudante arranca solo al iniciar sesión, **sin pedir permiso**, y los íconos de apps-administrador siguen funcionando.
- [ ] Apagar la opción → Windows pide permiso una vez (para sacar la tarea). Al reiniciar ya no arranca el ayudante.
- [ ] Revisar en el Programador de tareas de Windows que existe/desaparece la tarea "McBar Tray Helper" al prender/apagar.
- [ ] Preferencias → Instalación → "Crear acceso directo en el menú Inicio" → aparece McBar en el menú Inicio (buscar «McBar») y lo abre. Probar también estando sin instalar.
- [ ] Preferencias → Instalación → "Desinstalar McBar…" → pide confirmación; al aceptar, vuelve la barra de Windows, desaparece el acceso directo y McBar se cierra. En "Aplicaciones instaladas" de Windows ya no figura.
- [ ] Versión de Store: la sección "Instalación" no aparece en Preferencias.

### Versión 1.9.28
- [ ] Preferencias → Bandeja del sistema → prender "Permitir abrir íconos de apps que corren como administrador". Tocar un ícono que corre como admin (ej. NVIDIA, si aparece) → Windows pide permiso una vez (cartel de administrador); después ese ícono abre la app / muestra el menú. En el log: "Ayudante del systray: conectado".
- [ ] Apagado (de fábrica): no pide permiso y esos íconos siguen sin responder (como antes). Al salir de McBar, la copia ayudante se cierra (no queda un McBar.exe de más).

### Versión 1.9.27
- [ ] Win+Mayús+E → abre el visor; tocar un emoji lo escribe en el navegador/Word que tengas abierto (sin cerrar la app). Los botones de arriba saltan a cada categoría; la ✕ cierra. Apagar el atajo en Preferencias → Teclado.
- [ ] Menú de McBar → "Protector de pantalla": pantalla negra con reloj que se mueve; cualquier tecla/clic/movimiento lo cierra. Ponerlo en una esquina activa (Preferencias → Esquinas activas) y llevar el mouse ahí también lo lanza.

### Versión 1.9.26
- [ ] Seleccionar texto (en el navegador, Word, etc.) → Win+Mayús+L → lo lee en voz alta. Apretar otra vez → corta. Lo mismo desde el menú de McBar → "Leer en voz alta la selección".
- [ ] Sin nada seleccionado → avisa "No hay texto seleccionado". El portapapeles queda como estaba (lo que tenías copiado sigue ahí).
- [ ] Apagar el toggle en Preferencias → Teclado → Win+Mayús+L deja de leer.

### Versión 1.9.25
- [ ] Sacar una captura (Win+Mayús+4) → tocar la miniatura → se abre el editor. Probar Lápiz, Flecha, Rectángulo, Resaltar y Texto; cambiar color; Deshacer. Guardar sobrescribe el archivo; Copiar lo deja en el portapapeles; Listo cierra.
- [ ] La flecha tiene punta; el resaltador es semitransparente; el texto se escribe donde clickeás. Lo guardado tiene la calidad original.

### Versión 1.9.24
- [ ] Win+Mayús+T → elegir una zona con texto (un cartel, un PDF) → aviso "Texto copiado al portapapeles" y Ctrl+V pega el texto. Lo mismo desde el menú de McBar → "Copiar texto de la pantalla (OCR)".
- [ ] Una zona sin texto → avisa "No se encontró texto". Si Windows no tiene idioma de OCR, avisa eso.
- [ ] Apagar el toggle en Preferencias → Teclado → Win+Mayús+T deja de hacer OCR.

### Versión 1.9.23
- [ ] Preferencias → General → "Modo noche": prenderlo de noche (o con "todo el día") entibia la pantalla; la intensidad cambia cuánto. Apagarlo devuelve los colores. Salir de McBar también los devuelve.
- [ ] Con un monitor/driver que ignore la rampa de gamma, no pasa nada raro (no rompe).

### Versión 1.9.22
- [ ] Clic derecho en una app fijada del Dock → Opciones → "Abrir al iniciar sesión": tildarlo crea la entrada de inicio (se ve en Administrador de tareas → Inicio); destildarlo la saca. Reiniciar Windows → la app arranca sola cuando está tildado.
- [ ] En una app de la Store fijada, lo mismo (arranca con `explorer.exe shell:AppsFolder`).

### Versión 1.9.21
- [ ] Abrir Preferencias: la primera pestaña es General; el orden de las pestañas es el nuevo; cada ajuste sigue en su lugar y funciona. Los botones Acerca de / Salir siguen abajo.

### Versión 1.9.19
- [ ] Clic izquierdo en un ícono del área de notificaciones que antes no abría → abre la app. Clic derecho → el menú aparece y se queda.
- [ ] Al cerrar McBar, el "tiempo de bloqueo de foco" de Windows vuelve a su valor (no quedan apps robando foco).

### Versión 1.9.18
- [ ] Instalar McBar → queda McBar en el menú Inicio de Windows; si se tildó, también en el escritorio. La carpeta está en %LocalAppData%\Programs\McBar.
- [ ] Menú de McBar (arriba izquierda) → "Abrir registro (diagnóstico)" abre el mcbar.log.

### Versión 1.9.17
- [ ] Clic izquierdo en un ícono del área de notificaciones que antes no abría → abre. Clic derecho → aparece y se queda el menú (no se cierra solo).
- [ ] Probar con varios (antivirus, audio, utilidades). Si alguno sigue sin andar, mirar el log (líneas "Tray").

### Versión 1.9.16
- [ ] Pasar el mouse por una miniatura del Organizador visual → aparece una crucita arriba a la izquierda; tocarla cierra esa app (todas sus ventanas) y la miniatura desaparece. Tocar el resto de la miniatura la sigue trayendo al frente.
- [ ] Cerrar la última de la franja → la franja se oculta.

### Versión 1.9.15
- [ ] Tocar un ícono del área de notificaciones que no responde y después abrir `%AppData%\McBar\mcbar.log`: tiene que aparecer una línea "Tray ... -> hwnd=... msgs=[...]". Si NO aparece, el clic no llega; si aparece pero el programa no reacciona, es del lado del programa/foco.

### Versión 1.9.14
- [ ] Área de notificaciones: tocar un programa que antes no abría (o su menú de clic derecho) → ahora abre / muestra el menú. Probar con varios (antivirus, utilidades, etc.).
- [ ] Arrastrar un archivo del escritorio y pararlo ~medio segundo sobre una miniatura de la franja del Organizador visual → esa ventana viene al frente; soltar el archivo cae en esa app.
- [ ] Lo mismo sobre el ícono de una app abierta en el Dock (Chrome, Word): a los ~0,6 s la ventana viene al frente. Si estaba minimizada, se restaura.
- [ ] Soltar el archivo sobre la Papelera sigue andando (no lo pisa el resorte).

### Versión 1.9.13
- [ ] Borrar un archivo desde el Explorador (no desde McBar): en ~2 s el ícono de la Papelera del Dock pasa a lleno. Vaciarla desde el Explorador → vuelve a vacío.
- [ ] WhatsApp (de la Store) abierto y fijado: muestra su ícono real en el Dock, no el genérico. Otras apps de la Store (Spotify, etc.) siguen con su ícono correcto.

### Versión 1.9.12
- [ ] Notebook 1366×768 con ajustes nuevos: el Dock sale más chico que en un monitor 1080p, y la ampliación acompaña. Con dos monitores de distinto tamaño, cada Dock tiene el suyo.
- [ ] Preferencias → Dock: "Tamaño automático según la pantalla" prendido; mover "Tamaño" → se apaga solo y queda el tamaño elegido. Prenderlo de nuevo → vuelve al automático.
- [ ] Alguien que venía con el Dock en otro tamaño: después de actualizar lo sigue teniendo igual.
- [ ] Borrar %AppData%\McBar\settings.json (o en otra PC) y abrir McBar: el Dock tiene Launchpad, Explorador y las apps fijadas en la barra de Windows. Sin nada fijado: las de ejemplo.
- [ ] Panel de widgets en una pantalla chica: no se sale por abajo de la pantalla.

### Versión 1.9.11
- [ ] Arrastrar un ícono fijado del Dock encima de la Papelera → "Quitar del Dock" arriba de la Papelera; al soltar se va con la nubecita.
- [ ] Una app abierta sin fijar → "Cerrar app"; al soltar se cierra.
- [ ] Una pila (Descargas) sobre la Papelera → "Quitar del Dock". La Papelera misma no se puede tirar.
- [ ] Archivo del escritorio sobre la Papelera → "Mover a la Papelera".

### Versión 1.9.10
- [ ] Notebook de 1366×768: el Launchpad muestra los nombres enteros debajo de cada ícono, sin que se corten las filas; los puntitos de las páginas quedan arriba del Dock.
- [ ] Monitor de 1920×1080: se ve igual que antes (7×5, íconos grandes).
- [ ] Cuadro de búsqueda: píldora oscura con "Buscar" legible, con tema Claro, Oscuro y Vidrio; al escribir se lee el texto.

### Versión 1.9.9
- [ ] Modo barra: maximizar el Explorador, Chrome y el Bloc de notas → todos quedan debajo de la barra. Win+← / Win+→ → la barra de título se ve.
- [ ] Los íconos del escritorio de la primera fila quedan debajo de la barra (si no, Escritorio → clic derecho → Ver → "Organizar íconos automáticamente" una vez).
- [ ] Pasar a píldora → las ventanas maximizadas suben hasta arriba. Volver a barra → bajan.
- [ ] Cerrar McBar → la pantalla queda entera para las ventanas. Reiniciar el Explorador → la barra sigue reservando su lugar.

### Versión 1.9.8
- [ ] Barra de arriba en modo barra (no píldora), "Abrir McBar al iniciar Windows" prendido: reiniciar la PC con el Explorador abierto maximizado → a los pocos segundos la ventana queda debajo de la barra, no tapada. Los íconos del escritorio de la primera fila quedan debajo de la barra.
- [ ] Una ventana acoplada a media pantalla (Win+←) queda con la barra de título visible.
- [ ] Reiniciar el Explorador (Administrador de tareas → Explorador de Windows → Reiniciar) → todo vuelve a quedar debajo de la barra.
- [ ] Cambiar entre píldora y barra en Preferencias → las ventanas maximizadas se acomodan solas.

### Versión 1.9.7
- [ ] Arrastrar un archivo del escritorio encima de la Papelera del Dock → aparece "Mover a la Papelera" arriba; al soltarlo va a la Papelera. Pasar por encima de otro ícono → el cartel desaparece.
- [ ] Abrir una carpeta de apps y una pila (en abanico, cuadrícula y lista), sacar el mouse lejos → se cierran en menos de un segundo. Moverse entre el Dock y la carpeta no la cierra. Clic derecho en una app de la carpeta → el menú no hace que se cierre.
- [ ] Apagar "Cerrar carpetas y pilas al sacar el mouse" → quedan abiertas hasta hacer clic afuera, como antes.

### Versión 1.9.6
- [ ] Con "Esconder el Dock con ventanas maximizadas" prendido: abrir el Explorador ya maximizado y maximizar/restaurar varias veces → siempre llega hasta abajo, sin hueco; al restaurar otra cosa y volver el Dock, la ventana maximizada no queda tapada.
- [ ] Win+Mayús+3 y luego Ctrl+V en Paint o WhatsApp → se pega la captura. Lo mismo con Win+Mayús+4 (zona y ventana).

### Versión 1.9.5
- [ ] Win+Tab: el fondo se ve suave y difuminado (sin cuadraditos), oscurecido, y la animación de abrir/cerrar sigue fluida.

### Versión 1.9.4
- [ ] Organizador visual prendido, con una app en la franja: los íconos del escritorio de la columna izquierda se pueden tocar y arrastrar; la miniatura sigue respondiendo al clic.

### Versión 1.9.3
- [ ] Win+Tab: el fondo es el fondo de pantalla difuminado y oscuro (no negro), con las miniaturas y los escritorios arriba.
- [ ] Maximizar una ventana con una ventanita chica abierta encima (por ejemplo un chat sin maximizar): el Dock se esconde y la ventana llega hasta abajo. Probarlo varias veces seguidas.

### Versión 1.9.2 (edición Store)
- [ ] En GitHub Actions aparecen dos archivos: McBar-win-x64 (el .exe de siempre) y McBar-Store-msix.
- [ ] El .exe de siempre se comporta igual que antes (instalador, "Instalar McBar…" al probar).
- [ ] La edición Store (instalada desde la Store o en modo prueba): no muestra el instalador ni "Instalar McBar…"; "Abrir McBar al iniciar Windows" aparece también en Configuración → Aplicaciones → Inicio; cursores, sonidos y modo oscuro automático cambian Windows de verdad.

### Versión 1.9.1
- [ ] Prender "Abrir McBar al iniciar Windows" y reiniciar la PC: la barra de Windows casi no se ve (como mucho una rayita) y McBar aparece antes que antes.
- [ ] Preferencias → Dock → "Botón de apagado en el Dock": aparece al lado de la Papelera con el símbolo rojo. Clic → Suspender / Reiniciar… / Apagar… / Bloquear / Cerrar sesión…; Reiniciar y Apagar piden confirmación (Cancelar no hace nada). Clic derecho → también "Quitar del Dock". Apagar la opción lo saca.

### Versión 1.9.0
- [ ] Tema Vidrio: abrir Notificaciones/widgets, Centro de control y Clima: sin recuadro claro alrededor, esquinas redondeadas, texto legible. Transparencia del vidrio en 100: se ve lo de atrás pero el texto se sigue leyendo.
- [ ] Tema Claro y Oscuro: los paneles se ven casi opacos y prolijos.

### Versión 1.8.9
- [ ] Maximizar una ventana: el Dock baja y se esconde, la ventana llega hasta abajo. Llevar el mouse al borde de abajo: el Dock aparece; al sacarlo se vuelve a esconder. Restaurar la ventana: el Dock vuelve a quedar fijo.
- [ ] Con dos monitores: maximizar en uno solo esconde el Dock de ese monitor.
- [ ] Apagar "Esconder el Dock con ventanas maximizadas": con la ventana maximizada el Dock queda fijo.

### Versión 1.8.8
- [ ] Abrir McBar.exe desde Descargas → "Probar sin instalar". En el menú de McBar aparece "Instalar McBar…" y en Preferencias el botón abajo. Al tocarlo: instalador con "Instalar" y "Ahora no". Instalar → "Abrir McBar": se cierra la copia de prueba y abre la instalada, con los mismos ajustes y sin que aparezca la barra de Windows.
- [ ] Con McBar instalado (abierto desde el menú Inicio) esas opciones NO aparecen.

### Versión 1.8.7
- [ ] Isla → Estilo → Vidrio: con una ventana detrás de la píldora (no maximizada) se ve esa ventana a través, sin recuadro. Transparencia del vidrio 0 → casi opaca; 100 → casi invisible pero la hora se lee.

### Versión 1.8.6
- [ ] Isla → Estilo → Vidrio: la píldora muestra el fondo de pantalla difuminado, SIN rectángulo alrededor, también al agrandarse (música, avisos). Transparencia del vidrio 0 → más oscura; 100 → se ve más el fondo pero la hora se sigue leyendo.
- [ ] Cambiar el fondo de pantalla: en menos de un minuto la píldora lo toma.

### Versión 1.8.5
- [ ] Isla dinámica → Estilo → Vidrio: la píldora deja ver el fondo difuminado. General → Transparencia del vidrio de 0 a 100: la píldora pasa de casi opaca a muy transparente. En pantalla completa no queda ningún recuadro difuminado suelto.
- [ ] Cambiar el ícono del Launchpad por los .icns de Launchpad de prueba: cambia.
- [ ] Estilo Mac → Oscuro/Claro desde las: se ve "19:00" / "7:00"; los nombres de las barras con la misma letra que los interruptores.

### Versión 1.8.4
- [ ] Clic derecho en el Launchpad del Dock → Ícono → Cambiar ícono… → un .icns moderno: cambia al toque. Uno viejo (Mac OS X 10.5/10.6): también cambia (más chico). Uno que no se pueda leer: aparece «No se pudo leer ese ícono» y queda el de antes.

### Versión 1.8.3
- [ ] Tema Vidrio → abrir Preferencias: se ve el fondo de pantalla difuminado detrás. Mover "Transparencia del vidrio" de 0 a 100: la ventana pasa de casi opaca a muy transparente.
- [ ] Minimizar Preferencias y volver a elegir "Preferencias de McBar…" desde el menú de McBar: vuelve al frente.
- [ ] Arrastrar una app fija del Dock y dejarla quieta encima de otra (~medio segundo, la de abajo se pone transparente) → soltar: aparece una carpeta con las dos (ícono con las apps en chiquito). Arrastrar una tercera encima: se agrega.
- [ ] Tocar la carpeta: panel con las apps; clic en una la abre (o la trae si está abierta). Clic en el nombre → cambiar el nombre.
- [ ] Clic derecho en una app del panel → Sacar de la carpeta: vuelve al Dock al lado. Con una sola app, la carpeta se deshace.
- [ ] Clic derecho en la carpeta → Deshacer la carpeta / Quitar del Dock. Clic derecho en una app fija → Opciones → Agregar a una carpeta → Carpeta nueva….
- [ ] Reordenar apps arrastrando sigue funcionando (pasando rápido por encima no arma carpetas).
- [ ] Con dos monitores: la carpeta aparece en los dos Docks.

### Versión 1.8.2
- [ ] Clic derecho en una app del Dock → Ícono → Cambiar ícono… → elegir un .icns (por ejemplo uno de macosicons.com): se ve nítido. Lo mismo con el Launchpad.
- [ ] Preferencias → Dock → paquete de íconos: una carpeta con .icns (nombre como la app, p. ej. "Google Chrome.icns") cambia esos íconos.
- [ ] Un .icns viejo o roto: queda el ícono original y en mcbar.log dice «Ícono .icns sin imágenes PNG».

### Versión 1.8.1
- [ ] Con "Tecla Windows sola: abrir el Launchpad": apretar y soltar Windows → solo el Launchpad (Inicio NO se abre). Win+E, Win+D, Win+flechas, Win+Mayús+S, Win+V y Win+L siguen funcionando.
- [ ] Elegir una ventana (aparecen sus menús) y minimizarla con su botón: en menos de medio segundo los menús se van solos y el foco queda en el escritorio. Si hay otra app abierta, quedan los menús de esa app.
- [ ] Win+Tab: al pasar el mouse por un escritorio aparece la × (y clic derecho → Cerrar escritorio): se cierra y sus ventanas pasan al de al lado. Con un solo escritorio no aparece.
- [ ] Clic derecho en Descargas o en una carpeta del Dock → Mostrar como → Abanico: esa pila se abre en abanico y las otras como dice Preferencias.
- [ ] Preferencias → Estilo Mac → "Agregar una carpeta al Dock…": aparece a la derecha del Dock.
- [ ] Preferencias → Dock → Forma de los íconos → Como en Mac: cada ícono suelto (no de la Tienda) queda sobre una placa de su color (Chrome tirando a rojo/amarillo, Edge a azul/verde, VS Code a azul…); los grises sobre gris claro.
- [ ] Preferencias: ningún texto de los interruptores se corta (los largos bajan de renglón). Ya no existe "Botones de colores en las ventanas".

### Versión 1.8.0 (Estilo Mac — todo arranca apagado)
- [ ] Abrir Preferencias → Estilo Mac: todos los interruptores apagados; Pilas del Dock en "Cuadrícula".
- [ ] Modo oscuro automático: poner "Oscuro desde las" en la hora actual → Windows pasa a oscuro en menos de 1 min. Volver a la hora de antes → claro.
- [ ] Cursores estilo Mac: cambia la flecha, la manito (en un link), el cursor de texto y la rueda al abrir una app. Apagar → vuelven los de antes. Probar con "Tamaño del puntero" grande.
- [ ] Sacudir el mouse rápido de lado a lado → aparece el puntero grande ~1 s. Un movimiento normal no lo dispara.
- [ ] Sonidos estilo Mac: vaciar la Papelera, conectar un pendrive, un aviso → suenan los nuevos. Apagar → vuelven los de antes.
- [ ] Clic en el fondo (no en un ícono) → se ven el escritorio; otro clic → vuelven las ventanas. Clic en un ícono → no pasa nada raro.
- [ ] Organizador visual: abrir 3 apps, pasar de una a otra → la anterior se minimiza y aparece a la izquierda con su foto e ícono; tocarla la trae. Con una ventana maximizada, la franja aparece al llevar el mouse al borde izquierdo.
- [ ] Win+Tab con "Escritorios con la imagen del fondo": arriba se ven los escritorios con el fondo; el actual con borde de color; tocar otro cambia.
- [ ] Capturas: Win+Mayús+3 → archivo en el Escritorio + sonido + miniatura. Win+Mayús+4 → arrastrar una zona; Espacio → elegir ventana (sale con sombra); Esc cancela. Win+Mayús+5 → barrita. Miniatura: clic abre, arrastrar a WhatsApp/Word la pega, clic derecho → Copiar / Mostrar en la carpeta / Borrar.
- [ ] Alt como Cmd: en el Bloc de notas Alt+A, Alt+C, Alt+V, Alt+Z funcionan; al soltar Alt no se activa el menú de la app. Alt+Q cierra la app; Alt+Espacio abre el buscador; Alt+Tab y Alt+F4 siguen igual.
- [ ] Menús reales: con Notepad++ o 7-Zip al frente, la barra muestra sus menús de verdad y las opciones funcionan; con Chrome se ven Archivo, Edición… como siempre.
- [ ] Pilas del Dock en Abanico y en Lista: tocar Descargas → se abren así; clic en un archivo lo abre.
- [ ] Modo juego prendido: no aparecen la franja ni el puntero grande, y Alt como Cmd no actúa.

### Versión 1.7.0
- [ ] Preferencias → Personalización → "Usar los fondos de McBar": aparece «Listo…», los 4 momentos muestran McBar-ondas-…-4k.jpg, se prende el interruptor y el fondo cambia al del momento actual. Existe `%AppData%\McBar\fondos` con los 4 archivos.
- [ ] Apretar otra vez el botón: no vuelve a copiar (los archivos no cambian de fecha).
- [ ] Prender "Usar también en la pantalla de bloqueo" → Win+L: la pantalla de bloqueo tiene la misma imagen. Con «Mostrar la imagen de fondo… en la pantalla de inicio de sesión» prendido, también al iniciar sesión.
- [ ] Apagarlo: la pantalla de bloqueo deja de cambiar sola (queda la última imagen).

### Versión 1.6.2
- [ ] Abrir el Launchpad (con el Dock en ocultación automática y con una ventana maximizada debajo): el Dock y la isla se ven encima; los íconos del Launchpad no quedan debajo del Dock. Tocar una app del Dock → se cierra el Launchpad y se abre la app.
- [ ] Elegir una ventana (aparecen Archivo, Edición…) y minimizarla con su botón: los menús desaparecen solos, sin tocar el escritorio.

### Versión 1.6.1
- [ ] Clic derecho en el Launchpad del Dock → Ícono → Cambiar ícono… → elegir un .png: cambia al toque y queda al reiniciar. "Volver al ícono original" lo deshace. Lo mismo con una app (Opciones → Ícono).
- [ ] Abrir una app que no está fijada; arrastrar su ícono hasta el medio de las fijas y soltar: queda fijada en ese lugar (sigue después de cerrarla).
- [ ] Launchpad: arrastrar una app hacia abajo (o arriba, o a un costado): el Launchpad se cierra; soltar en el Dock → se fija; soltar en el escritorio → acceso directo.
- [ ] Con el Launchpad abierto 10 segundos, el Dock no aparece por encima.
- [ ] Video en pantalla completa (YouTube F): la píldora desaparece y queda una rayita arriba al centro. Mouse a la rayita → vuelve la píldora; sacar el mouse → se esconde de nuevo.
- [ ] Maximizar una ventana (Chrome): la píldora se esconde y queda la rayita; mouse a la rayita → vuelve; restaurar la ventana → la píldora vuelve sola. Apagar "Esconder la isla con ventanas maximizadas" → con la ventana maximizada la píldora queda.
- [ ] Con avisos sin leer: tocar el globito con el número → se abre el panel de notificaciones debajo, la píldora no se agranda.
- [ ] Tema Vidrio → Preferencias → General → Transparencia del vidrio: mover la barra y ver que cambian Dock, barra y paneles.
- [ ] Preferencias → Dock: ya no está "Desenfoque detrás del Dock".
- [ ] Abrir Configuración, Calculadora y Fotos desde el Dock: el ícono fijo sigue ahí con su puntito de abierta, sin lugares vacíos al lado. Minimizar y restaurar: igual.

### Versión 1.6.0
- [ ] Centro de control, Widgets, Wi-Fi/Bluetooth/Sonido (con la barra de menú): aparecen con un rebote chiquito, se ve el fondo difuminado a través, sombra grande y suave alrededor (no un recuadro oscuro) y una línea de brillo arriba. Al cerrar, la sombra se va junto con el panel.
- [ ] Buscador (Win+S): aparece con rebote; escribir rápido no traba.
- [ ] Menús de la barra y del Dock: esquinas redondeadas, sombra suave, en el mismo lugar de siempre (no corridos).
- [ ] Tema claro: los paneles se ven bien (sin manchas oscuras).

### Versión 1.5.0
- [ ] Dos monitores con escalas distintas (Configuración → Pantalla): en los dos, Dock, barra/isla nítidos y del mismo tamaño visual; Launchpad, buscador (Win+S), Centro de control, Alt+Tab y Win+Tab aparecen centrados y enteros en el monitor correcto.
- [ ] Cambiar la escala de un monitor con McBar abierto → se rehace todo bien.
- [ ] Abrir y cerrar el Launchpad varias veces: la segunda vez aparece al instante. Pasar de página: fluido.
- [ ] Preferencias → Diagnóstico: después de mover el mouse por el Dock dice "Dock: 60 cuadros por segundo…" (o lo que dé el monitor) y "Launchpad: aparece en … ms".

### Versión 1.4.1
- [ ] Arrastrar un ícono fijado del Dock hasta la mitad de la pantalla (o a un costado): el ícono sigue al mouse con "Quitar del Dock"; esperar medio segundo y soltar → nubecita donde se soltó y el ícono sale del Dock. Volver al Dock sin soltar → vuelve a su lugar.
- [ ] Con ocultación automática: abrir el Launchpad, arrastrar una app hacia abajo → el Dock sube entero; soltar → queda fijada y el Dock se vuelve a esconder.
- [ ] Launchpad: arrastrar una app (de escritorio y una de la Tienda, como Calculadora) hacia un borde, se esconde el Launchpad, soltar en el escritorio → aparece el acceso directo y abre la app.
- [ ] Preferencias → Isla dinámica → Estilo: Negro / Grafito / Vidrio / Color cambia la píldora al toque, también con el tema Vidrio. Dock → Estilo: cada opción cambia el Dock.

### Versión 1.4.0
- [ ] Crear cuenta en macosicons.com y copiar la clave de la API. Preferencias → Dock → Íconos de macOSicons.com: pegarla → "Guardar clave" → dice "Clave guardada… quedan 50 de 50".
- [ ] "Bajar íconos ahora": va diciendo "Buscando Chrome… (3 de 40)". Al terminar, el Dock y el Launchpad muestran los íconos nuevos y dice cuántos bajó y cuántas búsquedas quedan.
- [ ] Una clave mal escrita → "macOSicons no aceptó la clave".
- [ ] "Ver créditos" abre creditos.txt con el autor de cada ícono.
- [ ] Exportar ajustes: el archivo NO tiene la clave.

### Versión 1.3.2
- [ ] Preferencias → Dock → Forma de los íconos → "Como en Mac": los íconos del Dock cambian al toque (Chrome, Explorador, etc. sobre una placa clara con esquinas suaves; Calculadora/Configuración de la Tienda recortadas). Abrir el Launchpad y Alt+Tab: igual. "Original" vuelve como estaba.
- [ ] Con un paquete de íconos elegido: también toman la forma.

### Versión 1.3.1
- [ ] Isla expandida → abrir el menú Archivo / Ventana / el de McBar: el menú se ve entero, encima de la píldora, y sigue encima después de unos segundos.
- [ ] Abrir Preferencias en una pantalla chica: la barra de título queda debajo de la píldora (no tapada).
- [ ] Modo juego → tocar "Juego" en la isla: el panel muestra 1/5/10/25 min completos y abajo el cuadro de minutos con "Iniciar".
- [ ] Minimizar 2 ventanas del Explorador → mouse sobre su ícono del Dock: se ven las dos miniaturas con la proporción correcta (si tarda, primero se ve el ícono). Pasar a otro ícono con la vista previa abierta → cambia sin esperar.
- [ ] Con la isla: maximizar una ventana → llega hasta arriba de todo (la píldora queda encima, sin franja vacía a los costados). Preferencias → Isla dinámica → "Dejar lugar arriba para la isla" la vuelve a reservar.
- [ ] Con un McBar.exe en el Escritorio que antes se abrió con "Probar sin instalar": reemplazarlo por la 1.3.1 y abrirlo → aparece el instalador.
- [ ] Preferencias → Diagnóstico: está "Si McBar se traba, reiniciarlo solo (a los 20 segundos)". Si alguna vez se traba: en `mcbar.log` aparece «La interfaz no responde…» con la tarea, y a los 20 s McBar vuelve solo (informe en `errores`).

### Versión 1.3.0
- [ ] Preferencias → Personalización → "+ Trabajo": aparece "Trabajo (en uso)". Cambiar el tamaño del Dock y fijar otra app; "+ Juegos (con modo juego)".
- [ ] Menú de McBar → Perfil → Trabajo: vuelve el Dock de Trabajo y el modo juego se apaga. → Juegos: vuelve lo que tenía Juegos y se prende el modo juego.
- [ ] Modo juego prendido: el Dock se esconde (aparece al llevar el mouse abajo), Win sola no abre nada, una esquina activa no hace nada, una notificación no sale en la isla pero queda en el centro. La isla dice "Juego"; tocándola → "Modo juego activado" → apagar.
- [ ] Centro de control → "Modo juego" prende/apaga. Buscador: "modo juego" + Enter. Escribir "trab" → "Usar el perfil Trabajo".
- [ ] Exportar ajustes… → guardar; cambiar algo; Importar ajustes… → vuelve como estaba (también los perfiles). Importar un .json cualquiera → "No se pudo importar".
- [ ] Fondo según la hora: prender, elegir imagen para el momento actual → cambia el fondo al toque. Cambiar la hora de Windows al momento siguiente → en menos de un minuto cambia.

### Consumo
- [ ] En reposo (sin tocar nada) McBar usa ~0 % de procesador.
- [ ] La memoria vuelve a bajar unos segundos después de cerrar el Launchpad o los paneles.

### Versión 1.9.78
- [ ] Dock: arrastrar la papelera hacia arriba, fuera del Dock → se tumba hacia la izquierda y se abre la tapa. Volver adentro del Dock → se endereza con un rebote y la tapa se cierra. No aparece el fantasma ni el cartel "Quitar del Dock".
- [ ] Soltar la papelera afuera del Dock con cosas en la papelera → queda tumbada unos segundos, se vacía, vuelve a su lugar y pasa a vacía (tapa cerrada, sin papel).
- [ ] Soltar la papelera adentro del Dock → vuelve a su lugar sin vaciar nada (los elementos siguen en la papelera).
- [ ] Vaciar desde el menú de la papelera ("Vaciar papelera…") sigue funcionando con su confirmación.
- [ ] Con la papelera animada apagada (Preferencias → Dock): arrastrarla afuera y soltarla vacía la papelera sin errores.
- [ ] Estilo Gota (Preferencias → Barra superior → Tipo: Gota): al tocar la gota de arriba, la isla se despliega centrada y pegada al borde, con el mismo ancho que la píldora. Tocar la gota de abajo: el Dock se despliega con su ancho real, pegado al borde.
- [ ] Con la gota: al alejar el mouse el panel se esconde y la gota vuelve a absorberse en el borde.
- [ ] Carpeta Mc: `src/McBar/app.manifest` y `McBar.csproj` muestran la misma versión (1.9.78).

### Versión 1.9.79
- [ ] Build de GitHub Actions: compila y los 342 tests pasan (incluido `Ajustes_LaGotaEsUnEstiloValido`).
- [ ] Preferencias → Barra superior → Tipo "Gota": al reiniciar McBar sigue en Gota (no vuelve a isla).

### Versión 1.9.80
- [ ] Stage Manager: con la app A al frente, abrir B (queda en la franja). Arrastrar un archivo sobre la miniatura de B → B viene al frente, la franja se queda visible. Mover el archivo a la ventana de B y soltarlo → B sigue al frente, la franja se actualiza, A queda en la franja minimizada. No vuelve A.
- [ ] Stage Manager: arrastrar un archivo sobre la franja sin soltarlo en ninguna miniatura → la franja se oculta al salir del borde al soltar, como antes.
- [ ] Papelera: sacarla del Dock hacia arriba → se tumba y se achica; no baja por debajo del borde inferior del Dock. Soltarla afuera → vacía y vuelve a su lugar. Soltarla adentro → solo vuelve.
- [ ] Preferencias → Barra superior → Tipo: solo "Barra de menú" e "Isla dinámica". No aparece "Gota".
- [ ] Build de GitHub Actions: compila y los 342 tests pasan (incluido `Ajustes_LaGotaOcultaSePasaABarraDeMenu`).

### Versión 1.9.81
- [ ] Aparece el ícono de McBar junto al reloj.
- [ ] Clic izquierdo y clic derecho en el ícono abren el mismo menú.
- [ ] "Abrir Preferencias" abre Preferencias.
- [ ] "Iniciar con Windows": al tildarla y destildarla cambia la clave `HKCU\...\Run` (entrada McBar). Se mantiene al reiniciar McBar.
- [ ] "Apps de la bandeja": lista apps del registro; las corriendo dicen "(corriendo)" y las cerradas están deshabilitadas. Tocar una corriendo trae su ventana al frente.
- [ ] "Salir de McBar" pide confirmación; al confirmar, McBar cierra y el ícono desaparece de la bandeja.
- [ ] Reiniciar el Explorador (`taskkill /f /im explorer.exe` y luego iniciarlo): el ícono de McBar vuelve a aparecer.
- [ ] Textos nuevos del menú de la bandeja pendientes de aprobación: "Apps de la bandeja", "(corriendo)", "(cerrada)".

### Versión 1.9.82
- [ ] Menú del ícono → "Bandeja": abre la ventana arriba a la derecha. Otra vez: la cierra.
- [ ] Arrastrar un archivo desde el Explorador y soltarlo en la bandeja: aparece en la lista, arriba. La bandeja no se cierra al arrastrar.
- [ ] Soltar el mismo archivo otra vez: no se repite.
- [ ] Arrastrar una fila hacia el Explorador o el escritorio: el archivo se copia o se mueve; la fila de la bandeja sigue ahí (solo guarda la ruta).
- [ ] Cerrar y volver a abrir McBar: la lista se mantiene (`bandeja.json` en la carpeta de ajustes).
- [ ] "Vaciar bandeja": la lista queda vacía y los archivos siguen en su carpeta.
- [ ] Un archivo que se borró después: aparece en gris y no se puede arrastrar.

### Versión 1.9.83
- [ ] Build de GitHub Actions: compila sin errores y los 342 tests pasan.

### Versión 1.9.84
- [ ] Build de GitHub Actions: compila y los 342 tests más los de `LyricsTests` pasan.
- [ ] Con Spotify (o YouTube en Edge) reproduciendo una canción conocida: menú del ícono → "Letras". Aparecen las líneas y la línea actual queda resaltada y acompaña el avance.
- [ ] Pausar: el resaltado se queda. Cambiar de canción: se recargan las letras de la nueva.
- [ ] Canción sin letra sincronizada en LRCLIB: aparece "Sin letras para esta canción".
- [ ] Sin conexión a internet: no se cae; muestra "Sin letras para esta canción".
- [ ] Cerrar la ventana con "Letras" de nuevo: se cierra; no queda ningún proceso de medios activo si la isla de medios está apagada.

### Versión 1.9.85
- [ ] Build de GitHub Actions: compila y pasan los tests, incluidos los de `PrayerTimesTests`.
- [ ] Sin pantalla visible todavía: no hay pruebas manuales de UI en esta versión.

### Versión 1.9.86
- [ ] Build de GitHub Actions: compila y pasan los tests, incluidos los de `GenieTests`.
- [ ] Dock → "Ocultar" (o Stage Manager al traer otra app): la ventana se achica hacia el centro inferior y desaparece. No se ven dos animaciones (la nativa y la nuestra).
- [ ] Restaurar esa ventana desde el Stage Manager o el Dock: sale desde el centro inferior hasta su lugar original.
- [ ] Ventana minimizada a mano (botón de Windows): se restaura sin efecto, como antes.
- [ ] Ventana con miniatura que no se puede capturar (protegida, p. ej. algunos reproductores): no se cuelga; se minimiza sin efecto.
- [ ] Pendiente: efecto genio para la papelera (no hecho).

### Versión 1.9.87
- [ ] Build de GitHub Actions: compila y pasan los tests, incluidos los de `GlassTests`.
- [ ] Sin cambios visibles: la apariencia es la de 1.9.86.

### Versión 1.9.88
- [ ] Build de GitHub Actions: compila y pasan los tests.
- [ ] Tema Vidrio sobre fondo de pantalla claro: al cabo de unos segundos la barra pasa a tinte claro con texto oscuro legible.
- [ ] Fondo oscuro: vuelve al vidrio oscuro de siempre, sin parpadeo al cambiar poco el fondo.
- [ ] Con otro tema (claro, oscuro o automático): no cambia nada y no se hace captura de pantalla.
- [ ] Si la barra no reacciona, anotar si el área de trabajo queda debajo de la barra (limitación conocida).

### Versión 1.9.89
- [ ] Build de GitHub Actions: las 356 pruebas pasan (la de horarios de oración, incluida).

### Versión 1.9.90
- [ ] Build de GitHub Actions: compila y pasan las pruebas, incluidas las de `NotchTrashTests`.
- [ ] Arrastrar una ventana por la barra de título y soltarla sobre la papelera del Dock: se achica hacia la papelera y queda minimizada. No se cierra.
- [ ] Hacer clic en una ventana sin arrastrarla, cerca de la papelera: no pasa nada.
- [ ] Arrastrar una ventana y soltarla lejos de la papelera: queda donde se soltó.
- [ ] Menú del ícono → "Notch": aparece la píldora arriba al centro. Un clic cambia de página (Ahora → Música → Oración).
- [ ] Página Música: muestra la canción que suena o "Sin música".
- [ ] Página Oración: muestra el próximo horario si hay coordenadas de clima; si no, "Sin horarios de oración".
- [ ] Volver a tocar "Notch": se cierra.

### Versión 1.9.91
- [ ] Build de GitHub Actions: compila y pasan las pruebas.
- [ ] No aparece el ícono de McBar junto al reloj.
- [ ] Menú del botón de McBar: aparecen Bandeja, Letras, Notch, Apps de la bandeja e Iniciar con Windows (tildable). Cada uno abre lo que corresponde.
- [ ] Preferencias: los bloques están en cinco grupos separados por líneas, en el orden de la lista de ETAPAS. Ningún texto cambió.

### Versión 1.9.92
- [ ] Build de GitHub Actions: compila y pasan las pruebas.
- [ ] Al arrancar y al cambiar de ventana, no hay repintado completo de todas las ventanas (antes sí).
- [ ] Pendiente, esperado: los íconos del escritorio siguen debajo de la barra de arriba (limitación conocida, etapa 12).

### Versión 1.9.93
- [ ] Build de GitHub Actions: compila y pasan las pruebas.
- [ ] En el log, "Íconos del escritorio: … bajados" aparece solo al arrancar o tras un cambio de área, no cada 10 s.
- [ ] Sigue pendiente: los íconos pueden quedar debajo de la barra de arriba (etapa 12).

### Versión 1.9.106 (Solo Dock: el estado son íconos del Dock)
- [ ] Build de GitHub Actions: compila y pasan las pruebas.
- [ ] Con "Solo Dock": al final del Dock aparecen el ícono de McBar, los de la bandeja, la batería (si hay), el Centro de control y el reloj.
- [ ] Esos íconos se amplían al pasar el mouse y rebotan al tocarlos, como las apps.
- [ ] El botón de McBar abre Preferencias; el reloj abre widgets; la batería y el Centro de control abren el Centro de control.
- [ ] Los íconos de la bandeja se ven y responden a clic izquierdo y derecho (el menú sale del ícono, no del borde de la pantalla).
- [ ] Al abrir o cerrar una app con ícono de bandeja, el ícono aparece o desaparece sin reiniciar McBar.
- [ ] Los glifos del reloj, de McBar y del Centro de control se ven bien (anotar si no se reconocen).
- [ ] Mandar `log.txt` si algo falla.

### Versión 1.9.105 (Solo Dock: menús hacia arriba y sin volumen ni Wi-Fi)
- [ ] Build de GitHub Actions: compila y pasan las pruebas.
- [ ] Con "Solo Dock": no hay botones de volumen ni Wi-Fi en la barra inferior.
- [ ] Con "Solo Dock": el menú de la bandeja, el de la batería y el del botón de McBar se abren hacia arriba, sin salir de la pantalla. Anotar si el borde del menú queda pegado o separado de la barra (ajustar el desplazamiento si hace falta).
- [ ] Con las otras opciones (barra de menú e isla): nada cambia.

### Versión 1.9.104 (corte del bucle con el Explorador)
Sin cambios visuales. Prueba con la barra de menú (modo predeterminado).
- [ ] Build de GitHub Actions: compila y pasan las pruebas.
- [ ] Al arrancar: la barra reserva el borde (`arriba=28`) y no aparecen avisos de "no reserva el lugar" en bucle.
- [ ] Ventanas maximizadas: no se ven detrás de la barra ni se bajan a los saltos (anotar si pasa).
- [ ] Log: los avisos "El área de trabajo no reserva..." aparecen como mucho unas pocas veces, no varias por segundo.
- [ ] Mandar `log.txt` si el problema sigue.

### Versión 1.9.103 (modo Solo Dock)
Nueva opción en Preferencias → Barra superior → Tipo: "Solo Dock". Por defecto no está activa.
- [ ] Build de GitHub Actions: compila y pasan las pruebas, incluidas las de `SoloDockTests`.
- [ ] Con "Barra de menú" o "Isla dinámica": nada cambia respecto de 1.9.102.
- [ ] Con "Solo Dock": no aparece la barra de menú ni la isla arriba; las ventanas maximizadas ocupan toda la pantalla.
- [ ] Con "Solo Dock": el Dock ocupa todo el ancho abajo y el estado está en el extremo derecho, a la misma altura del Dock.
- [ ] Con "Solo Dock": el botón de McBar (logo) abre el menú del sistema con Preferencias.
- [ ] Con "Solo Dock": la bandeja, la batería, la red, el volumen y el reloj responden a clic como en la barra.
- [ ] Con "Solo Dock" y muchas apps abiertas: los íconos no tapan el estado (anotar si pasa).
- [ ] Mandar `log.txt` si algo no cuadra.

### Versión 1.9.102 (vuelta a la reserva manual del principal)
La barra del monitor principal vuelve al camino de siempre. `PrimaryManagedBar` queda apagado (también en los ajustes guardados).
- [ ] Build de GitHub Actions: compila y pasan las pruebas, incluidas `Ajuste_PrimaryManagedBar_EstaApagadoDesde1_9_102` y `Migracion_1_9_102_ApagaPrimaryManagedBarQueQuedoEncendidoEnLaPrueba`.
- [ ] En el log no aparece "ManagedShell: barra AppBar en el principal".
- [ ] La barra de arriba del principal reserva el borde: `área de trabajo arriba=28` al arrancar y tras 3 segundos.
- [ ] Los íconos del escritorio no quedan debajo de la barra.
- [ ] Las ventanas maximizadas arrancan debajo de la barra y, al pasar a isla, ocupan toda la pantalla.
- [ ] Modo isla y de vuelta a barra: la reserva se libera y se vuelve a tomar sin dejar el borde en 0.
- [ ] Mandar `log.txt` si el `arriba` vuelve a 0 o la barra de Windows reaparece.

### Versión 1.9.95 (etapa 12, en prueba)
Por defecto la versión se comporta igual que la 1.9.94. Para probar el camino nuevo hay que activar `PrimaryManagedBar` en los ajustes (el archivo de ajustes de McBar; no hay pantalla para esto todavía).
- [ ] Build de GitHub Actions: compila y pasan las pruebas, incluido `PrimaryManagedBarTests` (ajuste apagado por defecto).
- [ ] Con el flag apagado: la barra y el Dock se ven y se comportan como en 1.9.94.
- [ ] Con el flag encendido: la barra del monitor principal aparece arriba y reserva el borde (las ventanas maximizadas arrancan debajo de ella).
- [ ] Con el flag encendido: los íconos del escritorio no quedan debajo de la barra.
- [ ] Con el flag encendido: un monitor secundario sigue mostrando su barra como antes (camino de 1.9.94).
- [ ] Con el flag encendido: ocultar la barra desde el menú la saca y la vuelve a mostrar, y se devuelve el lugar.
- [ ] Con el flag encendido: al salir de McBar, Windows vuelve a usar todo el borde superior.
- [ ] Con el flag encendido: un video a pantalla completa tapa la barra (limitación conocida: no se oculta sola).
- [ ] Mandar el log si algo no cuadra (sobre todo `log.txt` y el build).

### Versión 1.9.94
- [ ] Build de GitHub Actions: compila y pasan las pruebas (`Pildora_AlternaAhoraYOracion`).
- [ ] No está el ítem "Notch" en el menú del botón de McBar.
- [ ] Con la rueda del mouse sobre la píldora (sin música): la hora cambia a "Dhuhr 13:30" o al próximo horario, y vuelve a la hora.
- [ ] Con música sonando: la rueda no cambia nada; la píldora muestra la música.
- [ ] Clic en la píldora: sigue abriendo la isla como antes.
- [ ] Sin ciudad del clima: la página Oración dice "Sin ubicación".
- [ ] El ancho de la píldora con el texto de oración: anotar si se corta.
