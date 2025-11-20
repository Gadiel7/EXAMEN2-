using servidor.modelo;

namespace servidor.repositorio
{
    public class EmpleadoRepositorio : IEmpleadoRepositorio
    {
        private readonly List<Empleado> empleados = new();

        public void Agregar(Empleado empleado)
        {
            empleados.Add(empleado);
        }

        public Empleado? Buscar(int id)
        {
            return empleados.FirstOrDefault(e => e.Id == id);
        }

        public List<Empleado> Listar()
        {
            return empleados;
        }
    }
}
