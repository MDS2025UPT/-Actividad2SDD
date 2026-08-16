# Respaldo y restauracion

La base SQLite debe respaldarse diariamente fuera del directorio de despliegue. Detenga las escrituras
o use el comando de respaldo SQLite para copiar el archivo configurado en `DefaultConnection`; conserve
la copia con fecha y valide su integridad.

Para restaurar, detenga la aplicacion, conserve una copia del archivo actual, reemplace la base por el
respaldo verificado y arranque la aplicacion. Ejecute una consulta de lectura y una prueba de inicio de
sesion en un entorno aislado antes de reabrir el servicio. La restauracion se debe ensayar al menos cada
trimestre.
