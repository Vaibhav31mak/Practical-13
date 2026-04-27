using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// Please read comments for better understanding of what should be ideally done
// in a real-world application for better performance, security, and maintainability
// and why have I used certain practices.
namespace Test2.Models
{
    [Table("Employee")]
    public class Employee
    {
        // Ideally a Guid should be used as the primary key for better performance and security,
        // but I have used int Id here for the sake of following practical's requirements strictly.
        [Key] 
        public int Id { get; set; }

        [Required, MaxLength(50)] 
        public string FirstName { get; set; }

        [MaxLength(50)] 
        public string MiddleName { get; set; }

        [Required, MaxLength(50)] 
        public string LastName { get; set; }

        [Required, Column(TypeName = "Date")] 
        public DateTime DOB { get; set; }

        [Required, MaxLength(10)] 
        public string MobileNumber { get; set; }

        [MaxLength(100)]
        public string Address { get; set; }

        [Required] 
        public decimal Salary { get; set; }

        // This is the many side of OneToMany relationship with Designation.
        // An employee must have one designation, and a designation can have many employees.
        [Required(ErrorMessage = "Please select a designation.")]
        public int? DesignationId { get; set; }
        
        [ForeignKey("DesignationId")] 
        public virtual Designation Designation { get; set; }
    }
}