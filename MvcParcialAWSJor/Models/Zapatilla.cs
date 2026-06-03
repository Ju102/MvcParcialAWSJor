using System.ComponentModel.DataAnnotations.Schema;

namespace MvcParcialAWSJor.Models
{
    [Table("ZAPATILLAS")]
    public class Zapatilla
    {
        [Column("IDPRODUCTO")]
        public int Id { get; set; }

        [Column("NOMBRE")]
        public string Nombre { get; set; }

        [Column("DESCRIPCION")]
        public string Descripcion { get; set; }

        [Column("IMAGEN")]
        public string Imagen { get; set; }
    }
}
