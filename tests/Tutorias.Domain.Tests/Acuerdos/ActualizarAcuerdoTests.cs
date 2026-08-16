using Tutorias.Domain.Entities;
using Tutorias.Domain.Enums;
namespace Tutorias.Domain.Tests.Acuerdos;
public sealed class ActualizarAcuerdoTests { [Fact] public void Completion_records_timestamp() { var a = new Acuerdo(); a.Actualizar(EstadoAcuerdo.Cumplido, DateTimeOffset.UtcNow); Assert.NotNull(a.FechaCumplimientoUtc); } [Fact] public void Late_unfinished_agreement_is_visible_as_overdue() { var a = new Acuerdo { FechaCompromiso = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)) }; Assert.Equal(EstadoAcuerdo.Vencido, a.EstadoVisible(DateOnly.FromDateTime(DateTime.UtcNow))); } }
