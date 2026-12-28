using EmployeeRegistration.Models;

namespace EmployeeRegistration.Data.IData
{
    public interface IEmployeeRegistraion
    {
        bool SaveEmployeeRegistration(ModelEmployeeRegistration val);
    }
}
