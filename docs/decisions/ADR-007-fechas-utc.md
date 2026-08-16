# ADR-007: Instantes en UTC

**Contexto**: Las citas deben evitar ambiguedad de horarios y conservar historico correcto.

**Decision**: Guardar instantes en UTC y convertir a la zona institucional configurable para pantalla.

**Consecuencias**: Las reglas no dependen de una zona codificada; la configuracion controla la vista.

**Alternativas descartadas**: Almacenar hora local o codificar una zona en el dominio.
