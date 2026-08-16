using Tutorias.Domain.Entities;
namespace Tutorias.Application.Tests.Catalogos;
public sealed class CatalogosTests { [Fact] public void Academic_period_has_valid_date_range() { var period = new PeriodoAcademico { FechaInicio = new(2026, 1, 1), FechaFin = new(2026, 6, 1) }; Assert.True(period.FechaInicio < period.FechaFin); } }
