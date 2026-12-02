using ASP.NET_Step_3.Models;
namespace ASP.NET_Step_3.Services
{
    public class EmployeeService
    {
        public List<EmployeeModel> GetEmployees()
        {
            // Sample data for demonstration purposes
            return new List<EmployeeModel>
            {
                new EmployeeModel { Id = 1, Name = "John Doe", Position = "Software Engineer", Salary = 60000 },
                new EmployeeModel { Id = 2, Name = "Jane Smith", Position = "Project Manager", Salary = 75000 },
                new EmployeeModel { Id = 3, Name = "Mike Johnson", Position = "QA Analyst", Salary = 50000 }
            };
        }

    }
}
