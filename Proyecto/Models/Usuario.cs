using System.ComponentModel.DataAnnotations;

namespace BiblioSmart.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(
            ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(
            ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(
            ErrorMessage = "Ingrese un correo válido")]
        [Display(Name = "Correo")]
        public string Correo { get; set; }

        [Required(
            ErrorMessage = "La contraseña es obligatoria")]
        [MinLength(4,
            ErrorMessage = "Mínimo 4 caracteres")]
        [Display(Name = "Contraseña")]
        public string Password { get; set; }

        public string Rol { get; set; } = "Usuario";

        public ICollection<Prestamo>? Prestamos { get; set; }
    }
}