using System.ComponentModel.DataAnnotations;

namespace Projetinho.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }
        [Required (ErrorMessage = "O nome do usuario é obrigatorio")]
        public string? Nome { get; set; }
        [Required]
        [Display(Name = "E-maiu")]
        public string? Email { get; set; }
        [Required]
        public string? Senha { get; set; }
    }
}
