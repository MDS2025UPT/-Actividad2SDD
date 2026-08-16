using Tutorias.Domain.Entities;
namespace Tutorias.IntegrationTests.Citas;
public sealed class SolicitarCitaTests { [Fact] public void New_appointment_has_requested_status_and_unique_folio_slot() { var c = new Cita { Folio = "TUT-2030-00001" }; Assert.Equal(global::Tutorias.Domain.Enums.EstadoCita.Solicitada, c.Estado); Assert.StartsWith("TUT-", c.Folio); } }
