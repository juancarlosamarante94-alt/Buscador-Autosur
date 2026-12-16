# Buscador Autosur

Aplicacion de escritorio para Windows que permite:

- Buscar vehiculos por patente, modelo o motor.
- Buscar clientes por nombre, DNI o CUIT/CUIL.
- Leer agendas PDF, filtrar turnos Renault y excluir Nissan.
- Imprimir un turnero en A4 vertical con altura de fila ajustable.
- Exportar el turnero generado directamente a PDF.
- Copiar cualquier dato con doble clic.
- Buscar e instalar actualizaciones desde GitHub Releases.

## Privacidad

Las bases `clientes.dat` y `vehiculos.dat` no forman parte del repositorio ni de las actualizaciones. El instalador de actualización conserva las bases existentes en cada computadora. La primera instalación debe hacerse con el paquete completo entregado internamente.

## Publicar una actualización

1. Actualizar `UpdateManager.AppVersion` en `Buscador_VIN_Instalable/BuscadorVIN.cs`.
2. Subir los cambios a `main`.
3. El flujo de Windows compila la aplicación, ejecuta las pruebas del turnero y verifica la compilación del instalador.
4. Si todas las pruebas pasan, crea la etiqueta y la Release con `Buscador_Autosur_Actualizacion.zip`.

La aplicación consulta la Release más reciente cuando se presiona **Buscar actualizaciones**.

## Turnero actualizado — 1.2.9

Se trasladaron las mejoras del turnero de App repuestos 1.3.7. La grilla usa barras nativas y permite navegar con teclado, manteniendo fecha y hora fijas. La vista previa es independiente y se cierra desde el botón, la cruz o Esc. Incluye páginas y zoom. La altura mínima de turno impreso se puede ajustar de 28 a 60 mm, inicialmente 32 mm, tanto para imprimir como para exportar PDF.

El lector por encabezados incluye recuperación por posición de vehículo para agendas donde las horas quedan fuera de los límites del encabezado. Las pruebas usan un PDF sintético con siete Renault, dos Nissan, un horario vacío, cambios de escala y continuaciones entre páginas. También reproducen cero filas en el lector anterior y comprueban su recuperación. La verificación final con el PDF privado del usuario sigue pendiente; ese archivo no se publica en GitHub.

App taller mantiene Vehículos, Clientes y Turnero y su propio repositorio de actualizaciones. Sus rutas de instalación y bases locales se conservan.



## Agenda compartida — App taller 1.3.0

La pestaña Agenda es una lista general de turnos. La sucursal inicial es Trelew (101); otras sucursales están separadas por código y toman sus horarios de su primer reporte o de su propia configuración. El asesor es opcional. «Quién carga» identifica al operador declarado y el historial incluye también la cuenta de Windows.

1. En cada computadora, abrir Agenda y revisar Configurar agenda. Las cuatro deben apuntar a la misma carpeta compartida. La ruta predeterminada se configura para el equipo de Trelew; si una unidad de red no está conectada, seleccionar su ruta UNC desde Windows.
2. Identificar quién carga y elegir fecha/sucursal. La plantilla inicial de Trelew replica las 40 posiciones horarias del reporte suministrado, incluidos horarios simultáneos. Los días sin reporte usan esta plantilla. Se puede editar para días futuros sin mover reservas ya guardadas.
3. Importar varios XLS/XLSX originales de Autológica «Reserva de turnos». Se lee la fecha del filtro del documento, no la fecha 1900 de las celdas de hora. Las filas vacías representan posiciones disponibles. Los turnos existentes aparecen junto con las reservas manuales.
4. Buscar patente/vehículo y cliente en los DAT locales. Los vínculos registrados en turnos anteriores permiten reutilizar cliente, vehículo, teléfono y kilometraje. Verificar titular y datos de contacto al reservar; no se inventa una relación cuando las bases no la traen. Los DAT no se modifican.
5. Crear, editar, reprogramar o cancelar. La cancelación conserva el historial y libera la posición. Un nuevo archivo no borra reservas manuales, observaciones ni cancelaciones. Los casos dudosos de reprogramación u ocupación se muestran para revisión.
6. Vista previa e Imprimir turnero generan A4 del día/sucursal con todos los turnos activos, aunque la pantalla tenga búsqueda o filtros. Altura ajustable, texto largo con continuidad de páginas y botón Cerrar/Escape en vista previa. Microsoft Print to PDF puede seleccionarse desde el diálogo de impresión de Windows.

La agenda y su respaldo viven en la carpeta compartida (`agenda.xml`, `agenda.xml.bak`). Cada operación de escritura toma un bloqueo exclusivo de archivo, vuelve a leer la versión compartida y verifica horario y revisión antes de guardar con respaldo verificado y registro de recuperación. Si otro usuario modificó un turno, no se pisa esa edición. Sin conexión o permisos se muestra el error y no se guarda una copia local que pueda divergir. La app consulta los cambios cada cinco segundos mientras la pestaña está visible. Configuración de carpeta y nombre del operador quedan fuera de las carpetas reemplazables del instalador.

El bloqueo y las pruebas automáticas cubren cuatro operadores simultáneos en Windows; la conectividad y permisos de la carpeta empresarial deben verificarse desde las computadoras del taller. Usar una carpeta de red compartida con semántica de bloqueo de Windows; una carpeta replicada por sincronización no equivale a una única carpeta compartida.

Las pruebas usan reportes binarios XLS y XLSX ficticios, importaciones repetidas, cancelaciones, conflictos, cierres de formulario e impresión multipágina. No se suben reportes, DAT, reservas ni clientes reales a GitHub. El paquete incluye ExcelDataReader 3.8.0 (MIT), recuperado desde NuGet al compilar y copiado al instalador; no exige Excel instalado. La implementación del Turnero anterior conserva sus fuentes.


### Diagnóstico de acceso a la agenda (1.3.1)
Los errores de lectura de reportes y de acceso al archivo compartido identifican la operación, la ruta, la cuenta de Windows y el código del sistema. Configurar agenda > Probar carpeta comprueba bloqueo, lectura, creación y reemplazo con respaldo usando archivos de prueba propios. No cambia permisos ni desactiva la protección del servidor. Un permiso para crear archivos no acredita permiso para reemplazar archivos existentes. Si el servidor deniega el acceso, Sistemas debe revisar los permisos de Modificar de los cuatro usuarios en la carpeta y en los archivos indicados. La prueba distingue archivos propios de los permisos particulares de la agenda y su respaldo.


### Guardado en carpetas con permisos normales de escritura (1.3.2)
La agenda compartida deja de usar File.Replace, que puede solicitar WRITE_DAC para transferir metadatos y ser rechazado aun cuando el usuario puede escribir. Los archivos existentes se actualizan mediante sus mismos manejadores de lectura/escritura; no se cambian ACL, propietario ni atributo Solo lectura. No se elevan permisos.

Con agenda.lock exclusivo, se guarda y verifica por SHA-256 el respaldo anterior antes de escribir. Un registro pequeño (`agenda.xml.pendiente`) identifica el contenido previo y el esperado. La escritura se confirma y se verifica antes de retirar ese registro. Ante una interrupción, la siguiente operación comprueba si el cambio quedó completo, si quedó la versión anterior o si hay que restaurar un respaldo verificado. Una versión válida desconocida o un respaldo que no coincida se bloquean para revisión, sin reemplazarlos. Si falta la agenda y hay respaldo, no se crea una agenda vacía. Los lectores cooperan con el mismo bloqueo; las interrupciones pueden requerir recuperación antes de volver a operar.

Actualizar las cuatro computadoras a 1.3.2. La carpeta y los archivos siguen necesitando permisos normales de lectura/escritura y el bloqueo compartido. Sistemas conserva el control de esos permisos. Probar carpeta usa el método nuevo con archivos propios. El esquema de los turnos existentes sigue siendo compatible y los datos se conservan.

Las pruebas de Windows reproducen código 5 con una ACL de prueba que deniega cambiar permisos: el método anterior falla y el nuevo permite importar, volver a importar, guardar el respaldo y mantener intacta la ACL. También se simulan interrupciones, respaldos incorrectos y cambios externos para verificar la recuperación y los bloqueos de protección. No se usa la carpeta empresarial real en CI.


### Rueda y formato de impresión (1.3.3)
Las tablas de Agenda, Vehículos, Clientes, Turnero y búsquedas admiten rueda vertical sobre la tabla o sus barras sin cambiar el foco del buscador. Shift + rueda desplaza las columnas; también se admite rueda horizontal. Se respetan líneas o páginas configuradas en Windows y deltas pequeños de ruedas de precisión. El manejo se limita al control bajo el puntero, no actúa sobre formularios deshabilitados por un diálogo y se retira al cerrar la tabla.

Agenda imprime con el formato del Turnero existente: misma cabecera, fecha/hora, cliente/teléfono, vehículo/patente, VIN, motor cuando consta en la base, servicio debajo y casilla de control. La altura inicial es 32 mm, ajustable. Observaciones, kilometraje, asesor y estado provisorio se incorporan al texto del servicio. Las descripciones extensas continúan en otra hoja con los datos del turno repetidos. El Turnero anterior conserva su lector y su impresión.

Las pruebas de Windows verifican mensajes reales de rueda publicados en la cola de la interfaz y mensajes directos, barras propias y nativas, desplazamiento sin foco, Shift, rueda horizontal, acumulación de deltas, límites, tabla vacía, diálogos y liberación de filtros. Para descripciones normales, las imágenes de Agenda se comparan píxel a píxel con las del Turnero original en todas las páginas; se verifica por separado la continuidad de textos largos.

## Impresión de Agenda 1.3.4

Las pestañas Agenda y Turnero comparten el cálculo de cabeceras. La cabecera de cada turno se adapta al largo del cliente, teléfono, modelo y patente. El VIN y el motor se ubican debajo del modelo completo; el trabajo y las observaciones comienzan después de todos los datos de cabecera. Se conserva el formato A4, las fuentes, las posiciones normales y la altura mínima ajustable del Turnero. Los textos extensos de servicio siguen en la página siguiente. Imprimir no modifica ni reorganiza los datos guardados. Si un campo Modelo ya contiene servicios en la agenda de origen, se imprime tal como está para no inferir ni perder información.

Pruebas con datos ficticios: modelos y clientes de varias líneas completos, separación de cabecera/servicio, paginación y comparación del formato habitual con Turnero.

## Turnero de Repuestos en App taller — 1.3.5

La pestaña Turnero usa la misma implementación que App repuestos, tomada de `Buscador-Autosur-Objetivos` en el commit `a316e4e81087106f36791d90f73183b969b8ee83`: lectura de PDF, límites de columnas y exclusión de Acción, selección Renault, datos del cliente/vehículo, motor por VIN, vista previa, impresión, exportación PDF, márgenes, fuentes y altura inicial de 32 mm. Solo se adapta el nombre del tema visual a la clase ya existente en App taller; su estilo es equivalente. Un control SHA-256 verifica que el módulo copiado no tenga otras diferencias.

La pestaña Agenda conserva su implementación y sus datos. No se cambia App repuestos ni Surisan. Las pruebas nativas usan las mismas agendas PDF ficticias del Turnero de Repuestos y comprueban lectura, separación de campos, exclusión de Acción/Nissan, paginación, altura ajustable, navegación y cierre de vista previa.
