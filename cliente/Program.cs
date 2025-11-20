using servidor.controlador;
using servidor.repositorio;
using servidor.servicio;
using servidor.modelo;

class Program
{
    static void Main()
    {
        var empRepo = new EmpleadoRepositorio();
        var turRepo = new TurnoRepositorio();
        var turnoService = new AsignarTurnoService(empRepo, turRepo);
        var controller = new EmpleadoController(empRepo, turRepo);

        empRepo.Agregar(new Empleado { Id = 1, Nombre = "Juan Pérez", Cargo = "Cocinero" });
        empRepo.Agregar(new Empleado { Id = 2, Nombre = "Ana López", Cargo = "Mesera" });

        turnoService.AsignarTurno(1, DateTime.Now, DateTime.Now.AddHours(8));
        turnoService.AsignarTurno(2, DateTime.Now.AddHours(2), DateTime.Now.AddHours(10));

        controller.ListarConTurnos();

        Console.Write("\nIngrese ID de empleado a buscar: ");
        int id = int.Parse(Console.ReadLine());
        controller.BuscarEmpleadoConTurno(id);

        Console.WriteLine("\nFIN DEL SISTEMA");
    }
}
