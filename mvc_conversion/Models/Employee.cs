using System.ComponentModel.DataAnnotations;

namespace mvc_conversion.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string Task { get; set; }

        public string Status { get; set; }
    }
}
