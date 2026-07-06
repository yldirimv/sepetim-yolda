
using System.ComponentModel.DataAnnotations;
namespace marketapi.Models

{
    public class Employees
    {
        [Key]
        public int EmployeeId { get; set; } 
        public string EmployeeName { get; set; }
        public string EmployeeEmail { get; set; }   
        public string EmployeePassword { get; set; }
        public string EmployeeRole { get; set; }
    }
}
