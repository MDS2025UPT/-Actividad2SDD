# ADR-004: SQLite para el MVP

**Contexto**: El MVP inicia con una universidad y necesita persistencia sencilla.

**Decision**: SQLite mediante Entity Framework Core, transacciones breves e indices definidos.

**Consecuencias**: Operacion simple; la concurrencia de reservas se prueba y se migra si hay evidencia.

**Alternativas descartadas**: SQL Server y PostgreSQL se reservan para necesidad probada de volumen.
