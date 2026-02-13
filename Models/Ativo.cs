using System.ComponentModel.DataAnnotations;

namespace SistemaAtivos.Models
{
    public class Ativo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O número do patrimônio é obrigatório")]
        [Display(Name = "Número do Patrimônio")]
        public string Patrimonio { get; set; } = string.Empty;

        [Required(ErrorMessage = "O tipo de ativo é obrigatório")]
        [Display(Name = "Tipo de Ativo")]
        public string TipoAtivo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O número de série é obrigatório")]
        [Display(Name = "Número de Série")]
        public string NumeroSerie { get; set; } = string.Empty;

        [Required(ErrorMessage = "A marca é obrigatória")]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "O modelo é obrigatório")]
        public string Modelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "A localização é obrigatória")]
        [Display(Name = "Localização")]
        public string Localizacao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O responsável é obrigatório")]
        [Display(Name = "Responsável")]
        public string ResponsavelId { get; set; } = string.Empty;

        public Usuario? Responsavel { get; set; }

        [Display(Name = "Usuário Vinculado")]
        public string? UserVinculado { get; set; }

        [Display(Name = "Data de Cadastro")]
        public DateTime DataCadastro { get; set; } = DateTime.Now;
    }
}