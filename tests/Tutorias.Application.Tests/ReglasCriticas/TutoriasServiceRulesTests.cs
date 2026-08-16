using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tutorias.Application;
using Tutorias.Domain.Entities;
using Tutorias.Domain.Enums;
using Tutorias.Infrastructure;
using Tutorias.Infrastructure.Identity;
using Tutorias.Infrastructure.Persistence;

namespace Tutorias.Application.Tests.ReglasCriticas;

public sealed class TutoriasServiceRulesTests
{
    [Fact]
    public async Task Appointment_reactivates_the_period_that_contains_its_date()
    {
        await using var host = await TestHost.CreateAsync();
        var data = await host.SeedAppointmentAsync(new PeriodoAcademico
        {
            Nombre = "Inactivo",
            Activo = false,
            FechaInicio = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
            FechaFin = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10))
        });

        var appointment = await host.Service.SolicitarCitaAsync(data.StudentUserId, data.Request);

        Assert.True((await host.Db.Periodos.FindAsync(appointment.PeriodoId))!.Activo);
    }

    [Fact]
    public async Task Appointment_creates_a_period_when_existing_period_does_not_contain_its_date()
    {
        await using var host = await TestHost.CreateAsync();
        var data = await host.SeedAppointmentAsync(new PeriodoAcademico
        {
            Nombre = "Fuera de rango",
            FechaInicio = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),
            FechaFin = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(20))
        });

        var appointment = await host.Service.SolicitarCitaAsync(data.StudentUserId, data.Request);

        var period = await host.Db.Periodos.FindAsync(appointment.PeriodoId);

        Assert.NotNull(period);
        Assert.True(period.FechaInicio <= DateOnly.FromDateTime(data.Request.InicioUtc.UtcDateTime));
        Assert.True(period.FechaFin >= DateOnly.FromDateTime(data.Request.InicioUtc.UtcDateTime));
    }

    [Fact]
    public async Task Appointment_automatically_assigns_the_active_period_that_contains_its_date()
    {
        await using var host = await TestHost.CreateAsync();
        var period = new PeriodoAcademico
        {
            Nombre = "Primer cuatrimestre 2026",
            Cuatrimestre = 1,
            Anio = 2026,
            FechaInicio = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),
            FechaFin = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10))
        };
        var data = await host.SeedAppointmentAsync(period);

        var appointment = await host.Service.SolicitarCitaAsync(data.StudentUserId, data.Request);

        Assert.Equal(period.Id, appointment.PeriodoId);
    }

    [Fact]
    public async Task Appointment_creates_its_academic_period_when_none_exists()
    {
        await using var host = await TestHost.CreateAsync();
        var data = await host.SeedAppointmentAsync(null);

        var appointment = await host.Service.SolicitarCitaAsync(data.StudentUserId, data.Request);
        var period = await host.Db.Periodos.SingleAsync(x => x.Id == appointment.PeriodoId);

        Assert.Equal((data.Request.InicioUtc.Month - 1) / 4 + 1, period.Cuatrimestre);
        Assert.Equal(data.Request.InicioUtc.Year, period.Anio);
        Assert.True(period.Activo);
    }

    [Theory]
    [InlineData(15)]
    [InlineData(60)]
    public async Task Appointment_requires_exactly_thirty_minutes(int minutes)
    {
        await using var host = await TestHost.CreateAsync();
        var start = DateTimeOffset.UtcNow.AddDays(2);
        var request = new CrearCita(Guid.NewGuid(), start, start.AddMinutes(minutes), "Motivo", ModalidadCita.Presencial, null, null);

        await Assert.ThrowsAsync<DomainException>(() => host.Service.SolicitarCitaAsync(Guid.NewGuid(), request));
    }

    [Fact]
    public async Task Appointment_cannot_cross_midnight_even_when_it_lasts_thirty_minutes()
    {
        await using var host = await TestHost.CreateAsync();
        var start = new DateTimeOffset(DateTime.UtcNow.AddDays(2).Date.AddHours(23).AddMinutes(45), TimeSpan.Zero);
        var request = new CrearCita(Guid.NewGuid(), start, start.AddMinutes(30), "Motivo", ModalidadCita.Presencial, null, null);

        await Assert.ThrowsAsync<DomainException>(() => host.Service.SolicitarCitaAsync(Guid.NewGuid(), request));
    }

    [Fact]
    public async Task Tutor_cannot_create_availability_for_another_tutor()
    {
        await using var host = await TestHost.CreateAsync();
        var actor = Guid.NewGuid();
        host.Db.Tutores.AddRange(new Tutor { UsuarioId = actor, NumeroEmpleado = "T-1" }, new Tutor { UsuarioId = Guid.NewGuid(), NumeroEmpleado = "T-2" });
        await host.Db.SaveChangesAsync();
        var otherTutorId = await host.Db.Tutores.Where(t => t.UsuarioId != actor).Select(t => t.Id).SingleAsync();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => host.Service.CrearDisponibilidadPropiaAsync(actor, otherTutorId, new(DayOfWeek.Monday, new(9, 0), new(10, 0))));
        Assert.Empty(host.Db.Disponibilidades);
    }

    [Fact]
    public async Task Tutor_cannot_create_agreement_for_another_tutors_session()
    {
        await using var host = await TestHost.CreateAsync();
        var ownerUserId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var owner = new Tutor { UsuarioId = ownerUserId, NumeroEmpleado = "T-1" };
        host.Db.Tutores.AddRange(owner, new Tutor { UsuarioId = otherUserId, NumeroEmpleado = "T-2" });
        var appointment = new Cita { TutorId = owner.Id };
        var tutorial = new Tutoria { CitaId = appointment.Id, RegistradaPor = ownerUserId, FechaRegistroUtc = DateTimeOffset.UtcNow };
        host.Db.Citas.Add(appointment);
        host.Db.Tutorias.Add(tutorial);
        await host.Db.SaveChangesAsync();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => host.Service.CrearAcuerdoAsync(tutorial.Id, otherUserId, new("Acuerdo", ownerUserId, DateOnly.FromDateTime(DateTime.UtcNow))));
    }

    [Fact]
    public async Task Slots_less_than_twenty_four_hours_away_are_not_returned()
    {
        await using var host = await TestHost.CreateAsync();
        var tutor = new Tutor { UsuarioId = Guid.NewGuid() };
        host.Db.Tutores.Add(tutor);
        host.Db.Disponibilidades.Add(new Disponibilidad { TutorId = tutor.Id, DiaSemana = DateTime.UtcNow.DayOfWeek, HoraInicio = new(0, 0), HoraFin = new(23, 30) });
        await host.Db.SaveChangesAsync();

        var slots = await host.Tutores.HorariosDeMediaHoraAsync(tutor.Id, DateOnly.FromDateTime(DateTime.UtcNow));

        Assert.Empty(slots);
    }

    sealed class TestHost : IAsyncDisposable
    {
        readonly ServiceProvider provider;
        readonly IServiceScope scope;
        readonly string database;
        public ApplicationDbContext Db { get; }
        public ITutoriasService Service { get; }
        public ITutoresConsulta Tutores { get; }

        TestHost(ServiceProvider provider, IServiceScope scope, string database)
        {
            this.provider = provider;
            this.scope = scope;
            this.database = database;
            Db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Service = scope.ServiceProvider.GetRequiredService<ITutoriasService>();
            Tutores = scope.ServiceProvider.GetRequiredService<ITutoresConsulta>();
        }

        public static async Task<TestHost> CreateAsync()
        {
            var database = Path.Combine(Path.GetTempPath(), $"tutorias-tests-{Guid.NewGuid():N}.db");
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddHttpContextAccessor();
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite($"Data Source={database}"));
            services.AddIdentityCore<ApplicationUser>().AddRoles<IdentityRole<Guid>>().AddEntityFrameworkStores<ApplicationDbContext>();
            services.AddScoped<TutoriasService>();
            services.AddScoped<ITutoriasService>(provider => provider.GetRequiredService<TutoriasService>());
            services.AddScoped<ITutoresConsulta>(provider => provider.GetRequiredService<TutoriasService>());
            var provider = services.BuildServiceProvider();
            var scope = provider.CreateScope();
            var host = new TestHost(provider, scope, database);
            await host.Db.Database.EnsureCreatedAsync();
            return host;
        }

        public async Task<(Guid StudentUserId, CrearCita Request)> SeedAppointmentAsync(PeriodoAcademico? period)
        {
            var studentUserId = Guid.NewGuid();
            var tutor = new Tutor { UsuarioId = Guid.NewGuid() };
            var start = new DateTimeOffset(DateTime.UtcNow.AddDays(2).Date.AddHours(10), TimeSpan.Zero);
            Db.Estudiantes.Add(new Estudiante { UsuarioId = studentUserId, Matricula = $"M{Guid.NewGuid():N}", ProgramaId = Guid.NewGuid(), Semestre = 1 });
            Db.Tutores.Add(tutor);
            if (period is not null) Db.Periodos.Add(period);
            Db.Disponibilidades.Add(new Disponibilidad { TutorId = tutor.Id, DiaSemana = start.DayOfWeek, HoraInicio = TimeOnly.FromDateTime(start.UtcDateTime), HoraFin = TimeOnly.FromDateTime(start.AddHours(1).UtcDateTime) });
            await Db.SaveChangesAsync();
            return (studentUserId, new(tutor.Id, start, start.AddMinutes(30), "Motivo", ModalidadCita.Presencial, null, null));
        }

        public async ValueTask DisposeAsync()
        {
            await Db.DisposeAsync();
            scope.Dispose();
            await provider.DisposeAsync();
            SqliteConnection.ClearAllPools();
            if (File.Exists(database)) File.Delete(database);
        }
    }
}
