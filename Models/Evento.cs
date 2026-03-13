using System.ComponentModel.DataAnnotations;

namespace GestaoEventos.Models
{
    public class Evento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do evento é obrigatório")]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Data do Evento")]
        public DateTime Data { get; set; }

        [Display(Name = "Local")]
        public int LocalId { get; set; }
    }
}