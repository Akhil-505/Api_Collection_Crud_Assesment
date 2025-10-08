using Api_Collection_Crud.Models;

namespace Api_Collection_Crud.Repositories
{
    public interface IEmployeeRepo
    {
        IEnumerable<Employee> GetAllEmployees();
        Employee GetEmployeeById(int id);
        IEnumerable<Employee> GetEmployeeByDepartment(string name);
        void AddEmployee(Employee employee);
        void UpdateEmployee(Employee employee);
        void DeleteEmployee(int id);
        void UpdateEmployeeEmail(Employee employee);
        bool IsExists(int id);
    }
}
