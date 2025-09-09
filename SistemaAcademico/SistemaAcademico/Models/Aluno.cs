using System.ComponentModel.DataAnnotations;

namespace SistemaAcademico.Models
{
    public class Aluno
    {
        public int AlunoId { get; set; }
        [Required(ErrorMessage = "O RA é obrigatório.")]
        [Display(Name = "RA")]
        public string? Ra { get; set; }
        [Display(Name = "Usuários")]
        
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        
    }
}
