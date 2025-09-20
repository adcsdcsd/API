using System;
using System.ComponentModel.DataAnnotations;
using reservaCopropiedadModels;

namespace UsuarioModel
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string? Cedula { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Nombre { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Apellido { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string? CorreoElectronico { get; set; }

        [Required]
        [MaxLength(15)]
        public string? Celular { get; set; }

        [Required]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Ciudad { get; set; }

        [Required]
        [MaxLength(50)]
        public string? EstadoCivil { get; set; }

        public string? Foto { get; set; }  // Aquí puedes almacenar la URL o Base64 de la foto

        [Required]
        [MinLength(6)]  // Asegura que el password tenga al menos 6 caracteres
        public string? Password { get; set; } 
        
       
    }
}
