using System.ComponentModel.DataAnnotations;

namespace EmployeeRegistration.Models
{
    public class ModelEmployeeRegistration
    {
        public int Code { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }

        [EmailAddress]
        public string Email { get; set; }
        public string Role { get; set; }
        public string Address { get; set; }
        public  DateTime DOB { get; set; }
        public decimal Salary { get; set; }
        public bool isSuccess { get; set; }



    }
}
