using Api_Collection_Crud.Models;

namespace Api_Collection_Crud.Repositories
{
    public class CollectionRepo:IEmployeeRepo
    {
        public static List<Employee> employees = new List<Employee>{
            new Employee{Id=1,Name="Virat",Department="Cricket_Rcb",MobileNo=9999999999,EmailId="virat@gmail.com" },
            new Employee{Id=2,Name="Rohit",Department="Cricket_Mi",MobileNo=4545454545,EmailId="rohit@gmail.com"} };
        public IEnumerable<Employee> GetAllEmployees()
        {
            return employees;
        }
        public Employee GetEmployeeById(int id)
        {
            Employee employee = employees.FirstOrDefault(x => x.Id == id);
            return employee;
        }
        public IEnumerable<Employee> GetEmployeeByDepartment(string name)
        {
            List<Employee> employees1 = new List<Employee>();
            foreach(Employee employee in employees)
            {
                if (employee.Department == name)
                    { employees1.Add(employee); }
            }
            return employees1;
        }
        public void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }
        public void UpdateEmployee(Employee employee)
        {
            Employee employee1=employees.FirstOrDefault(e=>e.Id == employee.Id);
            employee1.Name = employee.Name;
            employee1.Department = employee.Department;
            employee1.MobileNo = employee.MobileNo;
            employee1.EmailId = employee.EmailId;
        }
        public void DeleteEmployee(int id)
        {
            Employee employee=employees.FirstOrDefault(e=>e.Id==id);
            employees.Remove(employee);
        }
        public void UpdateEmployeeEmail(Employee employee)
        {
            Employee employee1=employees.FirstOrDefault(e=>e.Id==employee.Id);
            employee1.EmailId=employee.EmailId;

        }
        public bool IsExists(int id)
        {
            bool exists = false;
            foreach (Employee employee in employees)
            {
                if (employee.Id == id)
                {
                    exists = true;
                    break;
                }
            }
            return exists ;
        }
    }
}
