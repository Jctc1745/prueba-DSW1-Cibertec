using System.ComponentModel.DataAnnotations;

namespace CibertecDemo.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        
        public string Correo { get; set; }

        [Required(ErrorMessage = "La clave es obligatoria")]
        
        public string Clave { get; set; }
    }
}