using System.ComponentModel.DataAnnotations;

namespace GestaoDeBiblioteca.Models
{
    public class Emprestimo
    {
        public int Id { get; set; }

        public int LivroId { get; set; }
        public Livro? Livro { get; set; }

        public int AlunoId { get; set; }
        public Aluno? Aluno { get; set; }

        [Display(Name = "Data de Emprestimo")]
        public DateTime DataEmprestimo { get; set; }

        [Display(Name = "Data de Devolução")]
        public DateTime? DataDevolucao { get; set; }

    }
}
