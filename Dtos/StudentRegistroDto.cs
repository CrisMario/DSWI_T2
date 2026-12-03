using System.ComponentModel.DataAnnotations;

namespace DSWI_T2.Dtos
{
    public class StudentRegistroDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
        [MaxLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(1, ErrorMessage = "Debe seleccionar al menos un curso")]
        public List<int> CourseIds { get; set; } = new List<int>();
    }
}
