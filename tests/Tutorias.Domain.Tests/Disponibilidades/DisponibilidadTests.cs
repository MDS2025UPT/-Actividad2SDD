using Tutorias.Domain.Entities;
namespace Tutorias.Domain.Tests.Disponibilidades;
public sealed class DisponibilidadTests { [Fact] public void End_must_be_after_start() { var d = new Disponibilidad { HoraInicio = new(10, 0), HoraFin = new(10, 0) }; Assert.Throws<DomainException>(d.Validar); } [Fact] public void Valid_interval_is_accepted() { var d = new Disponibilidad { HoraInicio = new(9, 0), HoraFin = new(10, 0) }; d.Validar(); } }
