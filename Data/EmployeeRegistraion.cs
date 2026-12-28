using EmployeeRegistration.Data.IData;
using EmployeeRegistration.Models;
using EmployeeRegistration.Services.IServices;

namespace EmployeeRegistration.Data
{
    public class EmployeeRegistraion : IEmployeeRegistraion
    {   
        public bool SaveEmployeeRegistration(ModelEmployeeRegistration val)
        {
            return true;
        }
    }
}
