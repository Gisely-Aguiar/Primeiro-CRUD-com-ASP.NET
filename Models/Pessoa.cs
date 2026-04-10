using System.ComponentModel.DataAnnotations;

namespace CadastroPessoas.Models
{
    public class Pessoa
    {
        public int PessoaId { get; set; }

        [MaxLength(100)]
        public string Nome { get; set; }

        [MaxLength(100)]
        public string Sobrenome { get; set; }

        [MaxLength(11)]
        public string CPF { get; set; }

        public int Idade { get; set; }

        [MaxLength(20)]
        public string Telefone { get; set; }
    }
}
