# Investigacion Tecnica

## Decisiones

### Monolito MVC con Razor

**Decision**: una aplicacion ASP.NET Core sirve vistas y API.

**Razon**: comparte autenticacion, casos de uso y despliegue; reduce duplicacion y dependencias.

**Alternativas consideradas**: SPA independiente y microservicios. Se descartan por no aportar valor
al MVP y aumentar complejidad operativa.

### Identity con cookies

**Decision**: usar ASP.NET Core Identity con cookies seguras para la interfaz y API de la misma
aplicacion.

**Razon**: cubre contrasenas, bloqueo y roles sin crear autenticacion propia.

**Alternativas consideradas**: JWT y proveedores externos. Se descartan porque no hay clientes
separados ni requerimiento de federacion.

### SQLite y Entity Framework Core

**Decision**: SQLite es la persistencia inicial y EF Core se usa directamente mediante un contexto.

**Razon**: es suficiente para el MVP y minimiza administracion. Las transacciones breves, indices y
pruebas de concurrencia controlan el riesgo conocido.

**Alternativas consideradas**: SQL Server, PostgreSQL, repositorio generico y Unit of Work. Se
descartan inicialmente por mayor complejidad sin evidencia de necesidad.

**Limitacion documentada**: SQLite no traduce ordenamientos de `DateTimeOffset` en consultas EF Core.
Historial y agenda aplican primero filtros en SQLite y ordenan en memoria antes de paginar. Si el
volumen lo requiere, esta decision se reevalua con mediciones o al migrar la persistencia.

### Concurrencia de citas

**Decision**: validar superposiciones de tutor y estudiante dentro de una transaccion y responder
conflicto comprensible ante bloqueo o reserva competidora.

**Razon**: protege la regla critica sin infraestructura distribuida.

**Alternativas consideradas**: colas, bloqueos distribuidos y eventos. Se descartan por exceder el MVP.

### Validacion de reservas

**Decision**: el servidor valida periodo activo, pertenencia de la fecha, anticipacion, duracion de
30 minutos, intervalo del mismo dia, disponibilidad y propiedad del recurso antes de persistir.

**Razon**: los valores de formulario y API son entradas no confiables; publicar un horario no elimina
la necesidad de validar la misma regla al reservar.

### Archivos de justificacion

**Decision**: almacenar archivos fuera del directorio publico con nombre interno aleatorio y descarga
autorizada.

**Razon**: evita exposicion por URL y permite validar permisos en cada descarga.

**Alternativas consideradas**: almacenamiento publico y proveedor externo. Se descartan por riesgo o
dependencia adicional.

### Fechas y zona horaria

**Decision**: almacenar instantes en UTC y convertirlos para pantalla mediante una zona institucional
configurable; no codificar la zona en las reglas de dominio.

**Razon**: conserva orden cronologico correcto y permite cambios administrativos sin alterar datos.

### Alcance de coordinadores

**Decision**: un coordinador solo accede a los programas que tiene asignados.

**Razon**: resuelve la ambiguedad de la especificacion con el menor privilegio necesario.

## Supuestos Confirmados para el Plan

- Duracion predeterminada de cita: 30 minutos.
- Dias habiles: lunes a viernes; los festivos no se excluyen hasta contar con calendario institucional.
- Cada usuario tiene un rol principal; estudiantes y tutores pertenecen inicialmente a un programa.
- El administrador crea cuentas; no se envian correos durante el MVP.
- El enlace de una cita virtual lo proporciona manualmente el tutor.
