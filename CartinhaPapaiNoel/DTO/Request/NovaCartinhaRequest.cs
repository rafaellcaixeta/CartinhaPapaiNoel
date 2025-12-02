using System.ComponentModel.DataAnnotations;

namespace CartinhaPapaiNoel.DTO.Request
{
    public class NovaCartinhaRequest
    {
        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        [MinLength(3, ErrorMessage = "Nome deve ter no mínimo 3 caracteres")]
        [MaxLength(256, ErrorMessage = "Nome deve ter no máximo 50 caracteres")]
        public string NomeDaCrianca { get; set; }

        [Required(ErrorMessage = "O campo idade é obrigatório.")]
        [Range(0, 14, ErrorMessage = "A criança deve ter menor de 15 anos.")]
        public int IdadeDaCrianca { get;  set; }

        [Required(ErrorMessage = "O campo mensagem é obrigatório.")]
        [MaxLength(500, ErrorMessage = "A mensagem deve ter no máximo 500 caracteres")]
        public string TextoCarta { get;  set; }

        [Required(ErrorMessage = "O campo rua é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "A rua deve ter entre 3 e 20 caracteres")]
        public string Rua { get;  set; }

        [Required(ErrorMessage = "O campo numero é obrigatório.")]
        public int Numero { get;  set; }

        [Required(ErrorMessage = "O campo bairro é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "O Bairro deve ter entre 3 e 20 caracteres")]
        public string Bairro { get;  set; }

        [Required(ErrorMessage = "O campo cidade é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "A Cidade deve ter entre 3 e 20 caracteres")]
        public string Cidade { get;  set; }

        [Required(ErrorMessage = "O campo estado é obrigatório.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "A Estado deve ter entre 3 e 20 caracteres")]
        public string Estado { get;  set; }

        [Required(ErrorMessage = "O campo cep é obrigatório.")]
        [StringLength(9, ErrorMessage = "O CEP deve ter 9 digitos")]
        public string CEP { get;  set; }
    }
}
