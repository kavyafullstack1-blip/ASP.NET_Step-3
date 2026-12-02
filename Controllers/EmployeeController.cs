using ASP.NET_Step_3.Services;
using Microsoft.AspNetCore.Mvc;
using ASP.NET_Step_3.Models;


namespace ASP.NET_Step_3.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        [Route("GetEmployees")]
        public async Task<IActionResult> GetEmployees()
        {
            EmployeeService employeeService = new EmployeeService();
            //var Data = employeeService.GetEmployees();
            List<EmployeeModel> Data = employeeService.GetEmployees().ToList();
            return Ok(Data);
        }


    }
}
