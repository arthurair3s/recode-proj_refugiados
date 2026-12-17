using Microsoft.EntityFrameworkCore;

namespace Refugiados.Models
{
    public class BancoDeDados : DbContext
    {
        private readonly string _connectionString;

        // Usado pela injeção de dependência (Startup.ConfigureServices).
        public BancoDeDados(DbContextOptions<BancoDeDados> options) : base(options)
        {
        }

        // Mantido para cenários sem DI (migrations via CLI, testes).
        public BancoDeDados()
        {
            _connectionString = ResolverConnectionString();
        }

        public DbSet<Contato> Contatos { get; set; }
        public DbSet<Doacao> Doacoes { get; set; }
        public DbSet<Voluntariado> Voluntariados { get; set; }

        /// <summary>
        /// Lê a connection string da variável de ambiente. Nunca fica em código.
        /// Em desenvolvimento, cai no LocalDB como antes.
        /// </summary>
        public static string ResolverConnectionString()
        {
            var doAmbiente = System.Environment.GetEnvironmentVariable("ConnectionStrings__Refugiados");

            if (!string.IsNullOrWhiteSpace(doAmbiente))
            {
                return doAmbiente;
            }

            return @"Server=(localdb)\mssqllocaldb;Database=Refugiados;integrated security=true";
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionBuilder)
        {
            if (!optionBuilder.IsConfigured)
            {
                optionBuilder.UseSqlServer(_connectionString ?? ResolverConnectionString());
            }
        }
    }
}
