using Tutorias.Domain.Entities;
namespace Tutorias.IntegrationTests.Tutorias;
public sealed class RegistrarTutoriaTests { [Fact] public void Tutorial_record_is_linked_to_one_appointment() { var cita = Guid.NewGuid(); var t = new Tutoria { CitaId = cita, Tema = "Tema", Descripcion = "Descripcion", Resultado = "Resultado" }; Assert.Equal(cita, t.CitaId); } }
