using servidor.modelo;

namespace servidor.repositorio
{
    public interface IEmpleadoRepositorio
    {
        void Agregar(Empleado empleado);
        Empleado? Buscar(int id);
        List<Empleado> Listar();
    }
}
