using System.ComponentModel.DataAnnotations;

namespace SALA_CINE.Model;

public partial class sala_cine
{
    public int id_sala { get; set; }

    [Required(ErrorMessage = "El nombre de la sala es obligatorio")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
    public string nombre { get; set; } = null!;

    public bool estado { get; set; } = true;

    public virtual ICollection<pelicula_sala_cine> pelicula_sala_cines { get; set; } = new List<pelicula_sala_cine>();
}