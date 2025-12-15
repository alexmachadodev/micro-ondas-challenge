namespace Microondas.Infrastructure.Persistence;

public static class InicializadorBancoDados
{
    public static async Task Inicializar(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<MicroondasDbContext>();
        var hasher = serviceProvider.GetRequiredService<IPasswordHasher>();

        await context.Database.EnsureCreatedAsync();

        var usuarioRepository = serviceProvider.GetRequiredService<IUsuarioRepository>();
        
        if (await usuarioRepository.ObterPorNomeUsuario("admin") is null)
        {
            var adminUser = new Usuario
            {
                NomeUsuario = "admin",
                SenhaHash = hasher.Hash("admin")
            };
            await usuarioRepository.Adicionar(adminUser);
        }
    }
}
