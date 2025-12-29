using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlfaDarkDiamondz.Models
{
    public class Joya
    {

        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdJoya { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        public string ImagenUrl { get; set; }

        // FK
        public int IdCategoria { get; set; }
        public Categoria Categoria { get; set; }
    }
}
