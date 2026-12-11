namespace ResgateAnimal.Api.Models;

public class Animal
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;  
    public string Idade { get; set; } = string.Empty;     
    public string Porte { get; set; } = string.Empty;  
    public string Descricao { get; set; } = string.Empty;
    public string? FotoUrl { get; set; }                  
    public bool Adotado { get; set; }
}
