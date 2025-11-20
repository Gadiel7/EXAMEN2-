namespace servidor.modelo
{
    public class Turno
    {
        public int Id { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
}
