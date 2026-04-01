namespace SALA_CINE.Model
{
    public class PeliculaSalaCreateDto
    {
        public int id_pelicula { get; set; }
        public int id_sala { get; set; }
        public DateTime fecha_publicacion { get; set; }
        public DateTime fecha_fin { get; set; }
    }
}
