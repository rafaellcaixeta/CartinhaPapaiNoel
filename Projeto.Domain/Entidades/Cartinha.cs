using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Entidades
{
    public class Cartinha
    {
        public Cartinha(int IdCartinha, string NomeDaCrianca, int IdadeDaCrianca, string TextoCarta, string Rua,
            int Numero, string Bairro, string Cidade, string Estado, string CEP)
        {
            this.IdCartinha = IdCartinha;
            this.NomeDaCrianca = NomeDaCrianca;
            this.IdadeDaCrianca = IdadeDaCrianca;
            this.TextoCarta = TextoCarta;
            this.Rua = Rua;
             this.Numero = Numero;
            this.Bairro = Bairro;
            this.Cidade = Cidade;
            this.Estado = Estado;
            this.CEP = CEP;
        }
        public int IdCartinha { get; private set; }

        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        [MinLength(3, ErrorMessage = "Nome deve ter no mínimo 3 caracteres")]
        [MaxLength(256, ErrorMessage = "Nome deve ter no máximo 50 caracteres")]
        public string NomeDaCrianca { get; private set; }

        [Required(ErrorMessage = "O campo idade é obrigatório.")]
        [Range(0, 14, ErrorMessage = "A criança deve ter menor de 15 anos.")]
        public int IdadeDaCrianca { get; private set; }

        [Required(ErrorMessage = "O campo mensagem é obrigatório.")]
        [MaxLength(500, ErrorMessage = "A mensagem deve ter no máximo 500 caracteres")]
        public string TextoCarta { get; private set; }

        [StringLength(20, MinimumLength = 3, ErrorMessage = "A rua deve ter entre 3 e 20 caracteres")]
        public string Rua { get; private set; }
        public int Numero { get; private set; }

        [StringLength(20, MinimumLength = 3, ErrorMessage = "A rua deve ter entre 3 e 20 caracteres")]
        public string Bairro { get; private set; }

        [StringLength(20, MinimumLength = 3, ErrorMessage = "A rua deve ter entre 3 e 20 caracteres")]
        public string Cidade { get; private set; }

        [StringLength(20, MinimumLength = 3, ErrorMessage = "A rua deve ter entre 3 e 20 caracteres")]
        public string Estado { get; private set; }

        [StringLength(9, ErrorMessage = "O CEP deve ter 9 digitos")]
        public string CEP { get; private set; }

        public static class CartinhaFactory
        {
            public static Cartinha NovaCartinha(string pNomeDaCrianca, int pIdadeDaCrianca, string pCarta,
                string pRua, int pNumero, string pBairro, string pCidade, string pEstado, string pCEP)
            {
                return new Cartinha(0, pNomeDaCrianca, pIdadeDaCrianca, pCarta, pRua, pNumero, pBairro,
                    pCidade, pEstado, pCEP);
            }
        }
    }
}

