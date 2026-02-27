using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gestion_Restaurantes.Models
{
    [Table("Clientes")]
    public class Cliente
    {
        [Key]
        public int cliente_id { get; set; }

        [Required]
        public string nombre { get; set; }

        [Required]
        public string apellido { get; set; }

        public string email { get; set; }

        public string telefono { get; set; }
    }
}
