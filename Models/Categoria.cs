using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlfaDarkDiamondz.Models
{
    public class Categoria
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCategoria { get; set; }

        [Required]
        public string NombreCategoria { get; set; }

        // Navegación
        public ICollection<Joya> Joyas { get; set; }
    }
}