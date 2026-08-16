using Tutorias.Domain.Entities;
using Tutorias.Domain.Enums;
namespace Tutorias.Domain.Tests.Citas;
public sealed class RegistrarAsistenciaTests { [Fact] public void Confirmed_can_be_marked_absent() { var c = new Cita(); c.Confirmar(); c.RegistrarInasistencia(); Assert.Equal(EstadoCita.Inasistencia, c.Estado); } [Fact] public void Requested_cannot_be_marked_absent() => Assert.Throws<DomainException>(() => new Cita().RegistrarInasistencia()); }
