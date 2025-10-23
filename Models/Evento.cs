using System;
using System.ComponentModel.DataAnnotations;

namespace InscripcionesEventos.Models
{
    public class Evento
    {
        // Carné será la PK (string para permitir letras y dígitos).
        [Key]
        [Required(ErrorMessage = "El carné es obligatorio.")]
        [Display(Name = "Carné")]
        [StringLength(20, ErrorMessage = "El carné no puede superar 20 caracteres.")]
        public string Carne { get; set; }

        [Required(ErrorMessage = "El nombre del evento es obligatorio.")]
        [Display(Name = "Nombre del Evento")]
        [StringLength(100, ErrorMessage = "El nombre del evento no puede superar 100 caracteres.")]
        public string NombreEvento { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [Display(Name = "Fecha del Evento")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El lugar es obligatorio.")]
        [Display(Name = "Lugar")]
        [StringLength(150, ErrorMessage = "El nombre del lugar no puede superar 150 caracteres.")]
        public string Lugar { get; set; }

        [Required(ErrorMessage = "El nombre del inscrito es obligatorio.")]
        [Display(Name = "Nombre del Inscrito")]
        [StringLength(100, ErrorMessage = "El nombre del inscrito no puede superar 100 caracteres.")]
        public string NombreInscrito { get; set; }

        [Required(ErrorMessage = "El email es obligatorio.")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        public string Email { get; set; }
    }
}
