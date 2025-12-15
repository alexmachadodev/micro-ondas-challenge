namespace Microondas.Infrastructure.Persistence;

public class MicroondasDbContext(DbContextOptions<MicroondasDbContext> options) : DbContext(options)
{
    public DbSet<ProgramaAquecimento> Programas { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProgramaAquecimento>().HasKey(p => p.Id);
        
        modelBuilder.Entity<ProgramaAquecimento>().HasData(
            new ProgramaAquecimento { Id = 1, Nome = "Pipoca", Alimento = "Pipoca (de micro-ondas)", Tempo = 180, Potencia = 7, StringAquecimento = "*", Instrucoes = "Observar o barulho de estouros...", Customizado = false },
            new ProgramaAquecimento { Id = 2, Nome = "Leite", Alimento = "Leite", Tempo = 300, Potencia = 5, StringAquecimento = "%", Instrucoes = "Cuidado com aquecimento de líquidos...", Customizado = false },
            new ProgramaAquecimento { Id = 3, Nome = "Carnes de boi", Alimento = "Carne em pedaço", Tempo = 840, Potencia = 4, StringAquecimento = "#", Instrucoes = "Interrompa na metade e vire...", Customizado = false },
            new ProgramaAquecimento { Id = 4, Nome = "Frango", Alimento = "Frango (qualquer corte)", Tempo = 480, Potencia = 7, StringAquecimento = "@", Instrucoes = "Interrompa na metade e vire...", Customizado = false },
            new ProgramaAquecimento { Id = 5, Nome = "Feijão", Alimento = "Feijão congelado", Tempo = 480, Potencia = 9, StringAquecimento = "&", Instrucoes = "Deixe destampado...", Customizado = false }
        );

        modelBuilder.Entity<Usuario>().HasKey(u => u.Id);
    }
}
