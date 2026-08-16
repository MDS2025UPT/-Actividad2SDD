# ADR-006: Archivos fuera del directorio publico

**Contexto**: Las evidencias de inasistencia son privadas y requieren validacion.

**Decision**: Guardar fuera de `wwwroot` con nombre interno aleatorio y descarga autorizada.

**Consecuencias**: Cada descarga valida permisos; respaldo incluye base y archivos.

**Alternativas descartadas**: Exposicion publica por ruta y proveedor externo para el MVP.
