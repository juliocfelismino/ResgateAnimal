using System.ComponentModel.DataAnnotations;

namespace ResgateAnimal.Api.Models;

public class Comentario
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Autor { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Texto { get; set; } = string.Empty;

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? EditadoEm { get; set; }
}
