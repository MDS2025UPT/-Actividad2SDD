using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tutorias.Application;
using Tutorias.Domain.Entities;
using Tutorias.Domain.Enums;
using Tutorias.Infrastructure.Identity;
using Tutorias.Infrastructure.Persistence;

namespace Tutorias.Infrastructure;

public sealed class TutoriasService(ApplicationDbContext db, UserManager<ApplicationUser> users, IHttpContextAccessor http) : ITutoriasService, ITutoresConsulta
{
    public async Task<Estudiante> CrearEstudianteAsync(CrearEstudiante r, CancellationToken ct = default)
    {
        if (r.Semestre is < 1 or > 15 || string.IsNullOrWhiteSpace(r.Matricula)) throw new DomainException("La matricula y un semestre entre 1 y 15 son obligatorios.");
        await ProgramaActivo(r.ProgramaId, ct);
        var user = await CrearUsuario(r.Nombre, r.Apellidos, r.Correo, r.Contrasena, Roles.Estudiante);
        var entity = new Estudiante { UsuarioId = user.Id, Matricula = r.Matricula.Trim(), ProgramaId = r.ProgramaId, Semestre = r.Semestre };
        db.Estudiantes.Add(entity); await Guardar(ct); await Auditar(user.Id, "Crear", "Estudiante", entity.Id, ct); return entity;
    }

    public async Task<Tutor> CrearTutorAsync(CrearTutor r, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(r.NumeroEmpleado)) throw new DomainException("El numero de empleado es obligatorio.");
        await ProgramaActivo(r.ProgramaId, ct);
        var user = await CrearUsuario(r.Nombre, r.Apellidos, r.Correo, r.Contrasena, Roles.Tutor);
        var entity = new Tutor { UsuarioId = user.Id, NumeroEmpleado = r.NumeroEmpleado.Trim(), ProgramaId = r.ProgramaId, Especialidad = r.Especialidad };
        db.Tutores.Add(entity); await Guardar(ct); await Auditar(user.Id, "Crear", "Tutor", entity.Id, ct); return entity;
    }

    public async Task<IReadOnlyList<TutorDisponible>> DisponiblesAsync(CancellationToken ct = default)
    {
        return await (from tutor in db.Tutores.AsNoTracking()
                      join user in users.Users.AsNoTracking() on tutor.UsuarioId equals user.Id
                      where tutor.Activo && user.Activo && db.Disponibilidades.Any(item => item.TutorId == tutor.Id && item.Activa)
                      orderby user.Nombre, user.Apellidos
                      select new TutorDisponible(tutor.Id, user.Nombre + " " + user.Apellidos)).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<DateTimeOffset>> HorariosDeMediaHoraAsync(Guid tutorId, DateOnly fecha, CancellationToken ct = default)
    {
        var blocks = await db.Disponibilidades.AsNoTracking().Where(item => item.TutorId == tutorId && item.Activa && item.DiaSemana == fecha.DayOfWeek).ToListAsync(ct);
        var citas = await db.Citas.AsNoTracking().Where(item => item.TutorId == tutorId && (item.Estado == EstadoCita.Solicitada || item.Estado == EstadoCita.Confirmada || item.Estado == EstadoCita.Reprogramada)).ToListAsync(ct);
        var slots = new List<DateTimeOffset>();
        foreach (var block in blocks)
            for (var hora = block.HoraInicio; hora <= block.HoraFin.AddMinutes(-30); hora = hora.AddMinutes(30))
            {
                var inicio = new DateTimeOffset(fecha.ToDateTime(hora), TimeSpan.Zero);
                var fin = inicio.AddMinutes(30);
                if (inicio >= DateTimeOffset.UtcNow.AddHours(24) && !citas.Any(cita => inicio < cita.FinUtc && fin > cita.InicioUtc)) slots.Add(inicio);
            }
        return slots.OrderBy(slot => slot).ToList();
    }

    public async Task<IReadOnlyList<DayOfWeek>> DiasDisponiblesAsync(Guid tutorId, CancellationToken ct = default) => await db.Disponibilidades.AsNoTracking().Where(item => item.TutorId == tutorId && item.Activa).Select(item => item.DiaSemana).Distinct().ToListAsync(ct);

    public async Task<Disponibilidad> CrearDisponibilidadAsync(Guid tutorId, CrearDisponibilidad r, CancellationToken ct = default)
    {
        var d = new Disponibilidad { TutorId = tutorId, DiaSemana = r.DiaSemana, HoraInicio = r.Inicio, HoraFin = r.Fin }; d.Validar();
        if (await db.Disponibilidades.AnyAsync(x => x.TutorId == tutorId && x.Activa && x.DiaSemana == r.DiaSemana && r.Inicio < x.HoraFin && r.Fin > x.HoraInicio, ct)) throw new DomainException("El bloque se superpone con una disponibilidad existente.");
        db.Disponibilidades.Add(d); await Guardar(ct); await Auditar(null, "Crear", "Disponibilidad", d.Id, ct); return d;
    }
    public async Task<Disponibilidad> CrearDisponibilidadPropiaAsync(Guid userId, CrearDisponibilidad request, CancellationToken ct = default) => await CrearDisponibilidadAsync((await TutorDeUsuario(userId, ct)).Id, request, ct);
    public async Task<Disponibilidad> CrearDisponibilidadPropiaAsync(Guid userId, Guid tutorId, CrearDisponibilidad request, CancellationToken ct = default)
    {
        var tutor = await TutorDeUsuario(userId, ct);
        if (tutor.Id != tutorId) throw new UnauthorizedAccessException();
        return await CrearDisponibilidadAsync(tutor.Id, request, ct);
    }

    public async Task<IReadOnlyList<Disponibilidad>> DisponibilidadesPropiasAsync(Guid userId, CancellationToken ct = default)
    {
        var tutor = await TutorDeUsuario(userId, ct); return await db.Disponibilidades.AsNoTracking().Where(x => x.TutorId == tutor.Id).OrderBy(x => x.DiaSemana).ThenBy(x => x.HoraInicio).ToListAsync(ct);
    }

    public async Task CambiarEstadoDisponibilidadAsync(Guid id, Guid userId, bool activa, CancellationToken ct = default)
    {
        var tutor = await TutorDeUsuario(userId, ct); var d = await db.Disponibilidades.FindAsync([id], ct) ?? throw new DomainException("Disponibilidad no encontrada.");
        if (d.TutorId != tutor.Id) throw new UnauthorizedAccessException(); d.Activa = activa; await Guardar(ct); await Auditar(userId, activa ? "Activar" : "Desactivar", "Disponibilidad", id, ct);
    }

    public async Task<IReadOnlyList<Disponibilidad>> HorariosDisponiblesAsync(Guid tutorId, DateOnly fecha, CancellationToken ct = default)
    {
        if (fecha < DateOnly.FromDateTime(DateTime.UtcNow)) return [];
        var blocks = await db.Disponibilidades.AsNoTracking().Where(x => x.TutorId == tutorId && x.Activa && x.DiaSemana == fecha.DayOfWeek).OrderBy(x => x.HoraInicio).ToListAsync(ct);
        var booked = await db.Citas.AsNoTracking().Where(x => x.TutorId == tutorId && (x.Estado == EstadoCita.Solicitada || x.Estado == EstadoCita.Confirmada || x.Estado == EstadoCita.Reprogramada) && DateOnly.FromDateTime(x.InicioUtc.UtcDateTime) == fecha).Select(x => new { x.InicioUtc, x.FinUtc }).ToListAsync(ct);
        return blocks.Where(b => !booked.Any(c => TimeOnly.FromDateTime(c.InicioUtc.UtcDateTime) < b.HoraFin && TimeOnly.FromDateTime(c.FinUtc.UtcDateTime) > b.HoraInicio)).ToList();
    }

    public async Task<Cita> SolicitarCitaAsync(Guid userId, CrearCita r, CancellationToken ct = default)
    {
        if (r.InicioUtc < DateTimeOffset.UtcNow.AddHours(24) || r.FinUtc - r.InicioUtc != TimeSpan.FromMinutes(30) || r.InicioUtc.UtcDateTime.Date != r.FinUtc.UtcDateTime.Date || string.IsNullOrWhiteSpace(r.Motivo)) throw new DomainException("Selecciona un horario de 30 minutos el mismo dia, con al menos 24 horas de anticipacion y un motivo.");
        var student = await db.Estudiantes.SingleOrDefaultAsync(x => x.UsuarioId == userId && x.Activo, ct) ?? throw new DomainException("No fue posible completar la operacion con esta cuenta.");
        var tutor = await db.Tutores.SingleOrDefaultAsync(x => x.Id == r.TutorId && x.Activo, ct) ?? throw new DomainException("El horario seleccionado ya no esta disponible.");
        var day = r.InicioUtc.UtcDateTime;
        var appointmentDate = DateOnly.FromDateTime(day);
        var periodo = await ObtenerOCrearPeriodoActivoAsync(appointmentDate, ct);
        var available = await db.Disponibilidades.AnyAsync(x => x.TutorId == tutor.Id && x.Activa && x.DiaSemana == day.DayOfWeek && TimeOnly.FromDateTime(day) >= x.HoraInicio && TimeOnly.FromDateTime(r.FinUtc.UtcDateTime) <= x.HoraFin, ct);
        if (!available) throw new DomainException("El horario seleccionado ya no esta disponible.");
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var citasDeParticipantes = await db.Citas.Where(x => x.Estado != EstadoCita.Realizada && x.Estado != EstadoCita.Inasistencia && x.Estado != EstadoCita.Cancelada).Where(x => x.TutorId == tutor.Id || x.EstudianteId == student.Id).Select(x => new { x.InicioUtc, x.FinUtc }).ToListAsync(ct);
        if (citasDeParticipantes.Any(x => r.InicioUtc < x.FinUtc && r.FinUtc > x.InicioUtc)) throw new DomainException("Este horario acaba de ser reservado. Elige otro horario.");
        var year = r.InicioUtc.Year; var seq = await db.SecuenciasFolio.FindAsync([year], ct) ?? new SecuenciaFolioAnual { Anio = year }; if (seq.UltimoValor == 0) db.SecuenciasFolio.Add(seq); seq.UltimoValor++;
        var cita = new Cita { EstudianteId = student.Id, TutorId = tutor.Id, PeriodoId = periodo.Id, InicioUtc = r.InicioUtc, FinUtc = r.FinUtc, Motivo = r.Motivo.Trim(), Modalidad = r.Modalidad, Ubicacion = r.Ubicacion, EnlaceVirtual = r.EnlaceVirtual, Folio = $"TUT-{year}-{seq.UltimoValor:D5}" };
        db.Citas.Add(cita); await Guardar(ct); await tx.CommitAsync(ct); await Auditar(userId, "Solicitar", "Cita", cita.Id, ct); return cita;
    }

    public async Task<Cita> ConfirmarAsync(Guid id, Guid userId, CancellationToken ct = default) { var c = await CitaPropia(id, userId, ct); c.Confirmar(); await Guardar(ct); await Auditar(userId, "Confirmar", "Cita", id, ct); return c; }
    public async Task<Cita> CancelarAsync(Guid id, Guid userId, bool estudiante, string? motivo, CancellationToken ct = default) { var c = await db.Citas.FindAsync([id], ct) ?? throw new DomainException("Cita no encontrada."); var own = estudiante ? await db.Estudiantes.AnyAsync(x => x.Id == c.EstudianteId && x.UsuarioId == userId, ct) : await db.Tutores.AnyAsync(x => x.Id == c.TutorId && x.UsuarioId == userId, ct); if (!own) throw new UnauthorizedAccessException(); c.Cancelar(estudiante, DateTimeOffset.UtcNow, motivo); await Guardar(ct); await Auditar(userId, "Cancelar", "Cita", id, ct); return c; }
    public async Task RegistrarAsistenciaAsync(Guid id, Guid userId, bool inasistencia, CancellationToken ct = default) { var c = await CitaPropia(id, userId, ct); if (c.Estado != EstadoCita.Confirmada) throw new DomainException("Solo una cita confirmada admite asistencia o inasistencia."); if (inasistencia) c.RegistrarInasistencia(); await Guardar(ct); await Auditar(userId, inasistencia ? "Inasistencia" : "Asistencia", "Cita", id, ct); }

    public async Task<Tutoria> RegistrarTutoriaAsync(Guid id, Guid userId, CrearTutoria r, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(r.Tema) || string.IsNullOrWhiteSpace(r.Descripcion) || string.IsNullOrWhiteSpace(r.Resultado)) throw new DomainException("Tema, descripcion y resultado son obligatorios.");
        var c = await CitaPropia(id, userId, ct); if (await db.Tutorias.AnyAsync(x => x.CitaId == id, ct)) throw new DomainException("Esta cita ya tiene una tutoria registrada."); c.RegistrarTutoria();
        var t = new Tutoria { CitaId = id, Tema = r.Tema.Trim(), Descripcion = r.Descripcion.Trim(), Resultado = r.Resultado.Trim(), Observaciones = r.Observaciones, RegistradaPor = userId, FechaRegistroUtc = DateTimeOffset.UtcNow };
        db.Tutorias.Add(t); await Guardar(ct); await Auditar(userId, "Registrar", "Tutoria", t.Id, ct); return t;
    }

    public async Task<Acuerdo> CrearAcuerdoAsync(Guid id, Guid userId, CrearAcuerdo r, CancellationToken ct = default)
    {
        var t = await db.Tutorias.FindAsync([id], ct) ?? throw new DomainException("Tutoria no encontrada."); await CitaPropia(t.CitaId, userId, ct); if (string.IsNullOrWhiteSpace(r.Descripcion) || r.FechaCompromiso < DateOnly.FromDateTime(t.FechaRegistroUtc.UtcDateTime)) throw new DomainException("La fecha compromiso debe ser igual o posterior a la tutoria.");
        var a = new Acuerdo { TutoriaId = id, Descripcion = r.Descripcion.Trim(), ResponsableUsuarioId = r.ResponsableUsuarioId, FechaCompromiso = r.FechaCompromiso }; db.Acuerdos.Add(a); await Guardar(ct); await Auditar(userId, "Crear", "Acuerdo", a.Id, ct); return a;
    }
    public async Task<Acuerdo> ActualizarAcuerdoAsync(Guid id, Guid userId, ActualizarAcuerdo r, CancellationToken ct = default)
    {
        var a = await db.Acuerdos.FindAsync([id], ct) ?? throw new DomainException("Acuerdo no encontrado."); var t = await db.Tutorias.FindAsync([a.TutoriaId], ct) ?? throw new DomainException("Tutoria no encontrada."); var c = await CitaPropia(t.CitaId, userId, ct);
        a.Actualizar(r.Estado, DateTimeOffset.UtcNow); await Guardar(ct); await Auditar(userId, "Actualizar", "Acuerdo", id, ct); return a;
    }

    public async Task<Paged<Cita>> AgendaAsync(Guid userId, int page, int size, DateOnly? fecha = null, EstadoCita? estado = null, CancellationToken ct = default)
    {
        page = Math.Max(1, page); size = Math.Clamp(size, 1, 100); var tutor = await TutorDeUsuario(userId, ct); var q = db.Citas.AsNoTracking().Where(x => x.TutorId == tutor.Id); if (fecha is not null) q = q.Where(x => DateOnly.FromDateTime(x.InicioUtc.UtcDateTime) == fecha); if (estado is not null) q = q.Where(x => x.Estado == estado); var rows = await q.ToListAsync(ct); var total = rows.Count; return new(rows.OrderBy(x => x.InicioUtc).Skip((page - 1) * size).Take(size).ToList(), total, page, size);
    }
    public async Task<Paged<HistorialItem>> HistorialAsync(Guid userId, int page, int size, EstadoCita? estado = null, CancellationToken ct = default)
    {
        page = Math.Max(1, page); size = Math.Clamp(size, 1, 100); var e = await db.Estudiantes.SingleOrDefaultAsync(x => x.UsuarioId == userId, ct) ?? throw new UnauthorizedAccessException(); var q = db.Citas.AsNoTracking().Where(x => x.EstudianteId == e.Id); if (estado is not null) q = q.Where(x => x.Estado == estado); var rows = (await q.ToListAsync(ct)).OrderByDescending(x => x.InicioUtc).ToList(); var tutorIds = rows.Select(x => x.TutorId).ToList(); var tutors = await db.Tutores.Where(x => tutorIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, ct); var userIds = tutors.Values.Select(x => x.UsuarioId).ToList(); var names = await users.Users.Where(x => userIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, x => x.Nombre + " " + x.Apellidos, ct); var tutoria = await db.Tutorias.Where(x => rows.Select(c => c.Id).Contains(x.CitaId)).ToDictionaryAsync(x => x.CitaId, ct); var counts = await db.Acuerdos.GroupBy(x => x.TutoriaId).ToDictionaryAsync(x => x.Key, x => x.Count(), ct); var items = rows.Select(c => new HistorialItem(c.Id, c.Folio, c.InicioUtc, c.Estado, names[tutors[c.TutorId].UsuarioId], tutoria.TryGetValue(c.Id, out var t) ? t.Tema : null, tutoria.TryGetValue(c.Id, out var s) && counts.TryGetValue(s.Id, out var n) ? n : 0)).ToList(); return new(items.Skip((page - 1) * size).Take(size).ToList(), items.Count, page, size);
    }
    public async Task<Indicadores> IndicadoresAsync(Guid userId, Guid periodoId, Guid? programaId, CancellationToken ct = default)
    {
        var user = await users.FindByIdAsync(userId.ToString()); var administrador = user is not null && await users.IsInRoleAsync(user, Roles.Administrador);
        var periodo = periodoId == Guid.Empty ? await db.Periodos.Where(x => x.Activo && x.EsActual).FirstOrDefaultAsync(ct) : await db.Periodos.FindAsync([periodoId], ct);
        if (periodo is null) return new(0, 0, 0, 0, 0, 0, []);
        periodoId = periodo.Id;
        var assigned = db.AsignacionesCoordinacion.Where(x => x.CoordinadorId == userId).Select(x => x.ProgramaId);
        if (!administrador && programaId is not null && !await assigned.ContainsAsync(programaId.Value, ct)) throw new UnauthorizedAccessException();
        var allowed = administrador ? db.Programas.Select(x => x.Id) : programaId is null ? assigned : assigned.Where(x => x == programaId);
        var tutorIds = db.Tutores.Where(x => allowed.Contains(x.ProgramaId)).Select(x => x.Id); var rows = await db.Citas.Where(x => x.PeriodoId == periodoId && tutorIds.Contains(x.TutorId)).ToListAsync(ct); var ids = rows.Select(x => x.Id); var tutoriaIds = db.Tutorias.Where(x => ids.Contains(x.CitaId)).Select(x => x.Id); var acuerdos = db.Acuerdos.Where(x => tutoriaIds.Contains(x.TutoriaId));
        var counts = rows.GroupBy(x => (x.InicioUtc.Year, x.InicioUtc.Month)).ToDictionary(x => x.Key, x => x.Count()); var monthly = new List<IndicadorMensual>(); for (var month = new DateOnly(periodo.FechaInicio.Year, periodo.FechaInicio.Month, 1); month <= periodo.FechaFin; month = month.AddMonths(1)) monthly.Add(new(month.Year, month.Month, counts.GetValueOrDefault((month.Year, month.Month))));
        return new(rows.Count(x => x.Estado == EstadoCita.Solicitada), rows.Count(x => x.Estado == EstadoCita.Realizada), rows.Count(x => x.Estado == EstadoCita.Cancelada), rows.Count(x => x.Estado == EstadoCita.Inasistencia), await acuerdos.CountAsync(x => x.Estado == EstadoAcuerdo.Pendiente || x.Estado == EstadoAcuerdo.EnProceso, ct), await acuerdos.CountAsync(x => x.Estado != EstadoAcuerdo.Cumplido && x.FechaCompromiso < DateOnly.FromDateTime(DateTime.UtcNow), ct), monthly);
    }
    public async Task<IReadOnlyList<UsuarioItem>> UsuariosAsync(CancellationToken ct = default) { var list = await users.Users.OrderBy(x => x.Email).ToListAsync(ct); var result = new List<UsuarioItem>(); foreach (var u in list) result.Add(new(u.Id, u.Email ?? "", $"{u.Nombre} {u.Apellidos}", u.Activo, (await users.GetRolesAsync(u)).ToArray())); return result; }
    public async Task CambiarEstadoUsuarioAsync(Guid actorId, Guid userId, bool activo, CancellationToken ct = default) { if (actorId == userId) throw new DomainException("No puedes desactivar tu propio acceso."); var user = await users.FindByIdAsync(userId.ToString()) ?? throw new DomainException("Usuario no encontrado."); user.Activo = activo; var result = await users.UpdateAsync(user); if (!result.Succeeded) throw new DomainException("No fue posible actualizar el usuario."); await users.UpdateSecurityStampAsync(user); await Auditar(actorId, activo ? "Activar" : "Desactivar", "Usuario", userId, ct); }

    async Task<ApplicationUser> CrearUsuario(string n, string a, string correo, string password, string role) { var u = new ApplicationUser { UserName = correo, Email = correo, Nombre = n.Trim(), Apellidos = a.Trim() }; var result = await users.CreateAsync(u, password); if (!result.Succeeded) { if (result.Errors.Any(error => error.Code.Contains("Duplicate", StringComparison.OrdinalIgnoreCase))) throw new DomainException("El correo institucional ya esta registrado."); var message = string.Join(" ", result.Errors.Select(error => error.Description)); throw new DomainException(string.IsNullOrWhiteSpace(message) ? "No fue posible registrar el usuario. Verifica los datos capturados." : message); } await users.AddToRoleAsync(u, role); return u; }
    async Task<ProgramaAcademico> ProgramaActivo(Guid id, CancellationToken ct) => await db.Programas.SingleOrDefaultAsync(x => x.Id == id && x.Activo, ct) ?? throw new DomainException("El programa academico no esta disponible.");
    async Task<PeriodoAcademico> ObtenerOCrearPeriodoActivoAsync(DateOnly fecha, CancellationToken ct)
    {
        var periodo = await db.Periodos.Where(x => x.FechaInicio <= fecha && x.FechaFin >= fecha).OrderByDescending(x => x.EsActual).FirstOrDefaultAsync(ct);
        if (periodo is not null)
        {
            if (!periodo.Activo) { periodo.Activo = true; await Guardar(ct); }
            return periodo;
        }

        var cuatrimestre = (fecha.Month - 1) / 4 + 1;
        var inicio = new DateOnly(fecha.Year, (cuatrimestre - 1) * 4 + 1, 1);
        periodo = new PeriodoAcademico
        {
            Nombre = $"{(cuatrimestre == 1 ? "Primer" : cuatrimestre == 2 ? "Segundo" : "Tercer")} cuatrimestre {fecha.Year}",
            Cuatrimestre = cuatrimestre,
            Anio = fecha.Year,
            FechaInicio = inicio,
            FechaFin = inicio.AddMonths(4).AddDays(-1),
            EsActual = inicio <= DateOnly.FromDateTime(DateTime.UtcNow) && inicio.AddMonths(4).AddDays(-1) >= DateOnly.FromDateTime(DateTime.UtcNow)
        };
        db.Periodos.Add(periodo); await Guardar(ct); return periodo;
    }
    async Task<Tutor> TutorDeUsuario(Guid id, CancellationToken ct) => await db.Tutores.SingleOrDefaultAsync(x => x.UsuarioId == id && x.Activo, ct) ?? throw new UnauthorizedAccessException();
    async Task<Cita> CitaPropia(Guid id, Guid user, CancellationToken ct) { var c = await db.Citas.FindAsync([id], ct) ?? throw new DomainException("Cita no encontrada."); if (!await db.Tutores.AnyAsync(x => x.Id == c.TutorId && x.UsuarioId == user && x.Activo, ct)) throw new UnauthorizedAccessException(); return c; }
    async Task Guardar(CancellationToken ct) { try { await db.SaveChangesAsync(ct); } catch (DbUpdateException) { throw new DomainException("Este dato ya esta registrado. Verifica la informacion."); } }
    async Task Auditar(Guid? user, string accion, string entidad, Guid id, CancellationToken ct) { db.Auditorias.Add(new Auditoria { UsuarioId = user, Accion = accion, Entidad = entidad, EntidadId = id.ToString(), Resultado = "Correcto", TraceId = http.HttpContext?.TraceIdentifier ?? "sin-traza" }); await db.SaveChangesAsync(ct); }
}
