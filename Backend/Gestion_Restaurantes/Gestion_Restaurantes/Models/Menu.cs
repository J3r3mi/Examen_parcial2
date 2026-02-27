using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gestion_Restaurantes.Models
{
    [Table("Menus")]
    public class Menu
    {
        [Key]
        public int menu_id { get; set; }

        [Required]
        public string nombre { get; set; }

        public string descripcion { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Required]
        public decimal precio { get; set; }

        public bool disponible { get; set; }
    }
}
