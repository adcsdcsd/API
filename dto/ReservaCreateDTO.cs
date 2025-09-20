namespace reservaCopropiedadModels.DTOs
{
    public class ReservaCreateDTO
    {
        public int UsuarioId { get; set; }
        public int CopropiedadId { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public int HabSencillas { get; set; }
        public int HabDobles { get; set; }
        public int HabTriples { get; set; }
        public decimal CostoTotal { get; set; }
    }
}
