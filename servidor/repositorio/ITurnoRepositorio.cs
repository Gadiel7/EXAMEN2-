using servidor.modelo;

namespace servidor.repositorio
{
    public interface ITurnoRepositorio
    {
        void Agregar(Turno turno);
        List<Turno> ObtenerPorEmpleado(int idEmpleado);
    }
}
