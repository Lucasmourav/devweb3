namespace Projetinho.Models
{
    public class Aluno
    {
        public int AlunoId { get; set; }
        public string? Ra { get; set; }

        public Usuario? Usuario { get; set; }

        public int UsuarioId { get; set; }
    }
}
