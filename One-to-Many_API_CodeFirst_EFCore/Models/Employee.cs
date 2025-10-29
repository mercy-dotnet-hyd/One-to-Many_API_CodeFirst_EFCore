using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace One_to_Many_API_CodeFirst_EFCore.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string EmployeeName { get; set; }
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        // Navigation property (One-to-Many)
        public Department Department { get; set; }
    }
}
