using servidor.modelo;

namespace servidor.repositorio
{
    public class TurnoRepositorio : ITurnoRepositorio
    {
        private readonly List<Turno> turnos = new();

        public void Agregar(Turno turno)
        {
            turnos.Add(turno);
        }

        public List<Turno> ObtenerPorEmpleado(int idEmpleado)
        {
            return turnos.Where(t => t.IdEmpleado == idEmpleado).ToList();
        }
    }
}
