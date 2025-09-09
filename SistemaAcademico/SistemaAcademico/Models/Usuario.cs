using System.ComponentModel.DataAnnotations;

namespace SistemaAcademico.Models
{
    public class Usuario
    {
        
        public int UsuarioId { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [Display(Name = "Nome Completo")]
        public string? Nome { get; set; }
        [Required]
        [Display(Name = "E-mail")]
        public string? Email { get; set; }
        [Required]
        public string? Senha { get; set; }

    }
}
