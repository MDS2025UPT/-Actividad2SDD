# Guia de Validacion

## Prerrequisitos

- .NET SDK 10, herramientas de Entity Framework Core y una configuracion local sin secretos
  versionados.
- Definir administrador inicial de desarrollo y zona horaria institucional mediante configuracion
  local o variables de entorno.
- Aplicar la migracion inicial de manera explicita; no usar creacion automatica de base de datos.

## Escenarios de Validacion

1. Iniciar sesion con los cuatro roles y comprobar que cada panel y menu solo muestra sus acciones;
   usar el boton Cerrar sesion y verificar que el panel administrativo vuelve a solicitar credenciales.
2. Iniciar sesion como tutor y comprobar que el panel muestra accesos a Mi agenda y Disponibilidad.
2. Registrar estudiante y tutor, verificando unicidad de correo, matricula y numero de empleado.
3. Crear programa, periodo y disponibilidad; intentar un bloque superpuesto y confirmar su rechazo.
4. Como estudiante, reservar una cita futura en cinco pasos o menos; comprobar folio y estado
   `Solicitada`.
5. Enviar dos solicitudes para el mismo horario; comprobar que solo una se conserva y la otra informa
   el conflicto.
6. Confirmar, cancelar dentro y fuera de plazo, y reprogramar una cita; verificar las transiciones.
7. Registrar una tutoria y acuerdos; comprobar que no se permite una segunda tutoria y que vencidos
   se muestran como tales.
8. Registrar, descargar y resolver una justificacion, validando plazo, tipo, tamano y permisos.
9. Como coordinador, consultar indicadores y reporte de un programa asignado; comprobar que no puede
   acceder a otro programa y que la exportacion CSV conserva los filtros.
10. Ejecutar pruebas unitarias e integracion, incluidas autorizacion por rol y concurrencia de citas.

## Resultados Esperados

- Las operaciones exitosas muestran confirmacion visible y los errores conservan la captura cuando
  aplica.
- La solicitud solo publica bloques de 30 minutos con al menos 24 horas de anticipacion y rechaza
  periodos inactivos, fechas fuera del periodo o recursos no autorizados.
- Debe existir un periodo academico activo que incluya la fecha de la cita antes de iniciar el flujo
  de solicitud.
- Las respuestas API de error siguen `contracts/openapi.yaml` y contienen `traceId`.
- Las pruebas no dependen de servicios externos ni de orden de ejecucion.
