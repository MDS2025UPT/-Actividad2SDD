using Tutorias.Domain.Entities;
using Tutorias.Domain.Enums;
namespace Tutorias.Domain.Tests.Citas;
public sealed class ConfirmarCitaTests { [Fact] public void Requested_can_be_confirmed() { var c = new Cita(); c.Confirmar(); Assert.Equal(EstadoCita.Confirmada, c.Estado); } [Fact] public void Terminal_cannot_be_confirmed_again() { var c = new Cita { InicioUtc = DateTimeOffset.UtcNow.AddDays(2), FinUtc = DateTimeOffset.UtcNow.AddDays(2).AddMinutes(30) }; c.Confirmar(); c.RegistrarInasistencia(); Assert.Throws<DomainException>(c.Confirmar); } }
