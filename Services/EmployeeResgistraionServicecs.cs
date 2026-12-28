using EmployeeRegistration.Data.IData;
using EmployeeRegistration.Models;
using EmployeeRegistration.Services.IServices;

namespace EmployeeRegistration.Services
{
    public class EmployeeResgistraionServicecs : IEmployeeResgistraionServicecs
    {
        private readonly IEmployeeRegistraion _data;
        public bool SaveEmployeeRegistration(ModelEmployeeRegistration val)
        {
           return _data.SaveEmployeeRegistration(val);
        }
    }
}
