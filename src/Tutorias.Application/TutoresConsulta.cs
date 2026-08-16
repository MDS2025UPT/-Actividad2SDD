namespace Tutorias.Application;

public sealed record TutorDisponible(Guid Id, string Nombre);

public interface ITutoresConsulta
{
    Task<IReadOnlyList<TutorDisponible>> DisponiblesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<DayOfWeek>> DiasDisponiblesAsync(Guid tutorId, CancellationToken ct = default);
    Task<IReadOnlyList<DateTimeOffset>> HorariosDeMediaHoraAsync(Guid tutorId, DateOnly fecha, CancellationToken ct = default);
}
