using Tutorias.Domain.Entities;
using Tutorias.Domain.Enums;
namespace Tutorias.Domain.Tests.Citas;
public sealed class CancelarCitaTests { [Fact] public void Tutor_must_provide_reason() { var c = NewCita(); Assert.Throws<DomainException>(() => c.Cancelar(false, DateTimeOffset.UtcNow, null)); } [Fact] public void Cancelled_is_terminal() { var c = NewCita(); c.Cancelar(false, DateTimeOffset.UtcNow, "No disponible"); Assert.Equal(EstadoCita.Cancelada, c.Estado); Assert.Throws<DomainException>(() => c.Cancelar(false, DateTimeOffset.UtcNow, "Otra")); } static Cita NewCita() => new() { InicioUtc = DateTimeOffset.UtcNow.AddDays(2), FinUtc = DateTimeOffset.UtcNow.AddDays(2).AddMinutes(30) }; }
