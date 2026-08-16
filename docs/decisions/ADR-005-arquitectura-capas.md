# ADR-005: Arquitectura por capas sin repositorio generico

**Contexto**: Se necesita mantener reglas independientes de persistencia sin abstraer EF Core de mas.

**Decision**: Domain, Application, Infrastructure y Web; Application usa interfaces especificas y EF
Core se consume en Infrastructure.

**Consecuencias**: Dependencias claras y menor codigo ceremonial.

**Alternativas descartadas**: Repositorio generico, Unit of Work adicional y MediatR sin necesidad.
