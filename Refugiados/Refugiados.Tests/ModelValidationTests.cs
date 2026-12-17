using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Refugiados.Models;
using Xunit;

namespace Refugiados.Tests
{
    /// <summary>
    /// Valida as DataAnnotations dos modelos sem tocar no banco.
    /// </summary>
    public class ModelValidationTests
    {
        private static IList<ValidationResult> Validar(object modelo)
        {
            var contexto = new ValidationContext(modelo, null, null);
            var resultados = new List<ValidationResult>();
            Validator.TryValidateObject(modelo, contexto, resultados, validateAllProperties: true);
            return resultados;
        }

        [Fact]
        public void Contato_ComTodosOsCampos_EhValido()
        {
            var contato = new Contato
            {
                Nome = "Maria",
                Email = "maria@exemplo.org",
                Assunto = "Doação de agasalhos",
                Mensagem = "Gostaria de doar agasalhos."
            };

            Assert.Empty(Validar(contato));
        }

        [Fact]
        public void Contato_SemNome_EhInvalido()
        {
            var contato = new Contato
            {
                Email = "maria@exemplo.org",
                Assunto = "Doação",
                Mensagem = "Texto"
            };

            Assert.Contains(Validar(contato), r => r.MemberNames.Contains(nameof(Contato.Nome)));
        }

        // Casos que o EmailAddressAttribute do .NET realmente rejeita.
        // Ele é permissivo: "espaco @exemplo.org", por exemplo, passa.
        [Theory]
        [InlineData("sem-arroba")]
        [InlineData("maria@")]
        [InlineData("@exemplo.org")]
        [InlineData("maria@@exemplo.org")]
        public void Contato_ComEmailInvalido_EhRejeitado(string email)
        {
            var contato = new Contato
            {
                Nome = "Maria",
                Email = email,
                Assunto = "Doação",
                Mensagem = "Texto"
            };

            Assert.Contains(Validar(contato), r => r.MemberNames.Contains(nameof(Contato.Email)));
        }

        [Fact]
        public void Contato_ComMensagemAcimaDoLimite_EhInvalido()
        {
            var contato = new Contato
            {
                Nome = "Maria",
                Email = "maria@exemplo.org",
                Assunto = "Doação",
                Mensagem = new string('x', 1001)
            };

            Assert.Contains(Validar(contato), r => r.MemberNames.Contains(nameof(Contato.Mensagem)));
        }

        [Fact]
        public void Voluntariado_SemCpf_EhInvalido()
        {
            var voluntario = new Voluntariado
            {
                Nome = "João",
                Email = "joao@exemplo.org",
                Conselho = "CRM",
                Uf_Conselho = "SP",
                Numero_Conselho = "12345",
                Especialidade = "Clínica geral",
                Servicos = "Atendimento semanal"
            };

            Assert.Contains(Validar(voluntario), r => r.MemberNames.Contains(nameof(Voluntariado.CPF)));
        }

        [Fact]
        public void Doacao_SemDataDeNascimento_EhInvalida()
        {
            var doacao = new Doacao
            {
                Doadora = "Ana",
                Email = "ana@exemplo.org",
                Telefone = "11999999999",
                Doar = "Roupas",
                Data_Nascimento = null
            };

            Assert.Contains(Validar(doacao), r => r.MemberNames.Contains(nameof(Doacao.Data_Nascimento)));
        }
    }
}
