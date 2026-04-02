using System.ComponentModel.DataAnnotations;

namespace SALA_CINE.Model;

public partial class pelicula
{
    public int id_pelicula { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres")]
    public string nombre { get; set; } = null!;

    [Required]
    [Range(1, 500, ErrorMessage = "La duración debe estar entre 1 y 500 minutos")]
    public int duracion { get; set; }

    public bool estado { get; set; } = true;

    public virtual ICollection<pelicula_sala_cine> pelicula_sala_cines { get; set; } = new List<pelicula_sala_cine>();
}