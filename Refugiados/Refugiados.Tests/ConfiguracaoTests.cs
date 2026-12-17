using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Refugiados.Models;
using Xunit;

namespace Refugiados.Tests
{
    /// <summary>
    /// Cobre a externalização da connection string — o problema que o
    /// repositório original tinha, com a credencial escrita em código.
    /// </summary>
    public class ConfiguracaoTests : IDisposable
    {
        private const string Variavel = "ConnectionStrings__Refugiados";

        public ConfiguracaoTests() => Environment.SetEnvironmentVariable(Variavel, null);

        public void Dispose() => Environment.SetEnvironmentVariable(Variavel, null);

        [Fact]
        public void ResolverConnectionString_ComVariavelDeAmbiente_UsaOValorDoAmbiente()
        {
            Environment.SetEnvironmentVariable(Variavel, "Server=db,1433;Database=Refugiados;User Id=sa;Password=x");

            var resultado = BancoDeDados.ResolverConnectionString();

            Assert.Contains("Server=db,1433", resultado);
        }

        [Fact]
        public void ResolverConnectionString_SemVariavel_CaiNoLocalDb()
        {
            var resultado = BancoDeDados.ResolverConnectionString();

            Assert.Contains("localdb", resultado);
        }

        [Fact]
        public void ResolverConnectionString_NaoExpoeSenhaEmCodigo()
        {
            var resultado = BancoDeDados.ResolverConnectionString();

            Assert.DoesNotContain("Password=", resultado, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void BancoDeDados_ComInMemory_RegistraEConsultaUmContato()
        {
            var options = new DbContextOptionsBuilder<BancoDeDados>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using (var contexto = new BancoDeDados(options))
            {
                contexto.Contatos.Add(new Contato
                {
                    Nome = "Maria",
                    Email = "maria@exemplo.org",
                    Assunto = "Doação",
                    Mensagem = "Texto"
                });
                contexto.SaveChanges();
            }

            using (var contexto = new BancoDeDados(options))
            {
                Assert.Single(contexto.Contatos);
                Assert.Equal("Maria", contexto.Contatos.Single().Nome);
            }
        }
    }
}
