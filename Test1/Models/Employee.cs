using System;
using System.ComponentModel.DataAnnotations;

namespace Test1.Models
{
    // I have followed to practical's requirement strictly, but still mentioned in comments
    // what should be ideally done in a real-world application for better performance, security, and maintainability.
    public class Employee
    {
        // Used Id here for the sake of following practical's convention strictly.
        // But ideally a Guid should be used as the primary key for better performance and security.
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "First Name is required.")]
        [MaxLength(50, ErrorMessage = "First Name cannot exceed 50 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "DOB is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid Date of Birth format.")]
        public DateTime DOB { get; set; }

        // In the practical, the age is nullable, but ideally if DOB is required,
        // Age should not be nullable. It can be calculated from DOB.
        // In the terms of ER Diagram, one can say that Age is a derived attribute
        // from DOB, so it should not be stored in the database but for the sake of practical's
        // requirement, I will keep it as a nullable property and add to database
        public int Age {            
            get
            {
                var today = DateTime.Today;
                var age = today.Year - DOB.Year;
                if (DOB.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
    }
}