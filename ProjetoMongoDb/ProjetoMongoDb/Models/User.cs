using System.ComponentModel.DataAnnotations;

namespace ProjetoMongoDb.Models
{
    public class User
    {
        [Required]
        [Display(Name = "Nome Completo")]
        [NomeCompleto(ErrorMessage = "Preencha")]
        public string NomeCompleto { get; set; }

        [Required]
        [Display(Name = "E-mail")]
        public string Email { get; init; }

        [Required]
        [Display(Name = "Senha")]
        public string Password { get; init; }

    }
}
