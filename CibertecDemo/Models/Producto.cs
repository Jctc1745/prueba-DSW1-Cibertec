using System.ComponentModel.DataAnnotations;

namespace CibertecDemo.Models
{
    public class Producto
    {
        
        public int Id { get; set; }
        [Required(ErrorMessage ="El titulo es obligatorio")]
        public String Titulo { get; set; }
        [Required(ErrorMessage = "La descripcion es obligatorio")]
        public String Descripcion { get; set; }
        [Required(ErrorMessage = "El Precio es obligatorio")]
        public Decimal Precio { get; set; }
        [Required(ErrorMessage = "La categoria es obligatorio")]
        public String Categoria { get; set; }
    }
}
