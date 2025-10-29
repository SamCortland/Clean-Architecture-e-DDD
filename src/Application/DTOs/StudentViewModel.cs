using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class StudentViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(100, ErrorMessage = "Nome deve ter no máximo 100 caracteres")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Formato de e-mail inválido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Matrícula é obrigatória")]
        public string RegistrationNumber { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
