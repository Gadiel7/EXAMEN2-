using servidor.repositorio;

namespace servidor.controlador
{
    public class EmpleadoController
    {
        private readonly IEmpleadoRepositorio empleadoRepo;
        private readonly ITurnoRepositorio turnoRepo;

        public EmpleadoController(IEmpleadoRepositorio empRepo, ITurnoRepositorio turRepo)
        {
            empleadoRepo = empRepo;
            turnoRepo = turRepo;
        }

        public void ListarConTurnos()
        {
            var empleados = empleadoRepo.Listar();

            foreach (var emp in empleados)
            {
                Console.WriteLine($"\nEmpleado: {emp.Nombre} ({emp.Cargo})");

                var turnos = turnoRepo.ObtenerPorEmpleado(emp.Id);
                if (turnos.Count == 0)
                {
                    Console.WriteLine("  - Sin turnos asignados");
                }
                else
                {
                    foreach (var t in turnos)
                    {
                        Console.WriteLine($"  Turno: {t.FechaInicio} - {t.FechaFin}");
                    }
                }
            }
        }

        public void BuscarEmpleadoConTurno(int id)
        {
            var empleado = empleadoRepo.Buscar(id);
            if (empleado == null)
            {
                Console.WriteLine("\nEmpleado no encontrado.");
                return;
            }

            Console.WriteLine($"\nEmpleado encontrado: {empleado.Nombre} ({empleado.Cargo})");

            var turnos = turnoRepo.ObtenerPorEmpleado(id);
            foreach (var t in turnos)
            {
                Console.WriteLine($"Turno: {t.FechaInicio} - {t.FechaFin}");
            }
        }
    }
}
