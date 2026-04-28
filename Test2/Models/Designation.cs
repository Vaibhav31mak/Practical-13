using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test2.Models
{
    [Table("Designation")]
    public class Designation
    {
        [Key] public int Id { get; set; }

        [Required(ErrorMessage = "Designation is required."), MaxLength(50)]
        public string DesignationName { get; set; }

        // The ICollection<Employee> represents the one-to-many relationship between Designation and Employee.
        // Used ICollection here for better performance and to avoid unnecessary overhead of List.
        // ICollection consists of getter and setter, which allows Entity Framework to create a proxy for lazy loading if needed
        // using LINQ in future.
        public virtual ICollection<Employee> Employees { get; set; }
    }
}