using Tutorias.Domain.Entities;
using Tutorias.Domain.Enums;
namespace Tutorias.Domain.Tests.Acuerdos;
public sealed class CrearAcuerdoTests { [Fact] public void Agreement_starts_pending() { var a = new Acuerdo { FechaCompromiso = DateOnly.FromDateTime(DateTime.UtcNow) }; Assert.Equal(EstadoAcuerdo.Pendiente, a.Estado); } }
