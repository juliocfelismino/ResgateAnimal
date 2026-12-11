using Microsoft.EntityFrameworkCore;
using ResgateAnimal.Api.Models;

namespace ResgateAnimal.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Animal> Animais => Set<Animal>();
    public DbSet<Comentario> Comentarios => Set<Comentario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>().HasData(
            new Animal { Id = 1, Nome = "Jackson", Especie = "Cão", Idade = "Adulto", Porte = "Médio",
                Descricao = "Jackson tem jeito dócil. Mesmo sendo maltratado por outros animais, não se defende.",
                FotoUrl = "/img/animais/jackson.jpg" },
            new Animal { Id = 2, Nome = "Samira", Especie = "Gato", Idade = "Adulta", Porte = "Pequeno",
                Descricao = "Tímida no começo, mas vira uma sombra quando pega confiança.",
                FotoUrl = "/img/animais/samira.jpg" },
            new Animal { Id = 3, Nome = "Luana", Especie = "Cão", Idade = "Filhote", Porte = "Pequeno",
                Descricao = "A carinha perfeita, com focinho rosinha e olhinhos meio claros, acompanha esse temperamento afetuoso.",
                FotoUrl = "/img/animais/luana.jpg" }
        );
    }
}
