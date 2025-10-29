using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace One_to_Many_API_CodeFirst_EFCore.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [MaxLength(100)]
        public string DepartmentName { get; set; }
        // Navigation property (One-to-Many)
        public ICollection<Employee> Employee { get; set; }
    }
}
