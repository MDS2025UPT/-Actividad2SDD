using Tutorias.Domain.Entities;
using Tutorias.Domain.Enums;
namespace Tutorias.Domain.Tests.Citas;
public sealed class CitaRulesTests {
 [Fact] public void Confirmed_appointment_can_be_completed() { var cita = NewCita(); cita.Confirmar(); cita.RegistrarTutoria(); Assert.Equal(EstadoCita.Realizada, cita.Estado); }
 [Fact] public void Requested_appointment_cannot_be_completed() => Assert.Throws<DomainException>(() => NewCita().RegistrarTutoria());
 [Fact] public void Student_cannot_cancel_with_less_than_twelve_hours() => Assert.Throws<DomainException>(() => NewCita(DateTimeOffset.UtcNow.AddHours(11)).Cancelar(true, DateTimeOffset.UtcNow, null));
 static Cita NewCita(DateTimeOffset? start = null) => new() { InicioUtc = start ?? DateTimeOffset.UtcNow.AddDays(2), FinUtc = (start ?? DateTimeOffset.UtcNow.AddDays(2)).AddMinutes(30) };
}
