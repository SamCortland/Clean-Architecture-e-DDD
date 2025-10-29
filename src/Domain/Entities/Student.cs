using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Student
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string RegistrationNumber { get; set; }

        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        protected Student() { }

        public Student(string fullName, string email, string registrationNumber)
        {
            FullName = fullName;
            Email = email;
            RegistrationNumber = registrationNumber;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string fullName, string email)
        {
            FullName = fullName;
            Email = email;
        }
    }
}
