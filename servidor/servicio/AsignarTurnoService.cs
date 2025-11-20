using servidor.modelo;
using servidor.repositorio;

namespace servidor.servicio
{
    public class AsignarTurnoService
    {
        private readonly IEmpleadoRepositorio empleadoRepo;
        private readonly ITurnoRepositorio turnoRepo;

        public AsignarTurnoService(IEmpleadoRepositorio empRepo, ITurnoRepositorio turRepo)
        {
            empleadoRepo = empRepo;
            turnoRepo = turRepo;
        }

        public string AsignarTurno(int idEmpleado, DateTime inicio, DateTime fin)
        {
            var empleado = empleadoRepo.Buscar(idEmpleado);
            if (empleado == null)
                return "Empleado no encontrado";

            var turno = new Turno
            {
                Id = Guid.NewGuid().GetHashCode(),
                IdEmpleado = idEmpleado,
                FechaInicio = inicio,
                FechaFin = fin
            };

            turnoRepo.Agregar(turno);
            return $"Turno asignado a {empleado.Nombre}.";
        }
    }
}
