using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SALA_CINE.Model;

public partial class pelicula_sala_cine
{
    public int id_pelicula_sala { get; set; }

    [Required]
    public int id_pelicula { get; set; }

    [Required]
    public int id_sala { get; set; }

    [Required(ErrorMessage = "La fecha de publicación es obligatoria")]
    public DateOnly fecha_publicacion { get; set; }

    [Required(ErrorMessage = "La fecha de fin es obligatoria")]
    public DateOnly fecha_fin { get; set; }

    public bool estado { get; set; } = true;

    [JsonIgnore]
    public virtual pelicula? id_peliculaNavigation { get; set; } = null!;

    [JsonIgnore]
    public virtual sala_cine? id_salaNavigation { get; set; } = null!;
}