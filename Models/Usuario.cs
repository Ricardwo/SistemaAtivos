using Microsoft.AspNetCore.Identity;

namespace SistemaAtivos.Models
{
    public class Usuario : IdentityUser
    {
        public string NomeCompleto { get; set; } = string.Empty;
        public ICollection<Ativo> Ativos { get; set; } = new List<Ativo>();
    }
}