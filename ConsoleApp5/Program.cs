using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp5
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // await ConvertingToDTO();

            List<Employee> employees = new List<Employee>();
            using (var context = new AppDBContext())
            {
                employees = await context.Employees.AsNoTracking().ToListAsync();
                //var data = (from emp in employees
                //            where emp.Id == 1
                //            select emp).SingleOrDefault();
                //Console.WriteLine($"{data.Name}");
                employees= await context.Employees.AsNoTracking().ToListAsync();
                var data = employees.Where(emp => emp.Id == 1).FirstOrDefault();
            }
        }

        private static async Task ConvertingToDTO()
        {
            List<Employee> employeeList = new List<Employee>();
            List<EmployeeDTO> employeeDTOs = new List<EmployeeDTO>();
            using (var context = new AppDBContext())
            {
                employeeList = await context.Employees.AsNoTracking().ToListAsync();
                var data = (from emp in employeeList
                            where emp.Salary > 200000
                            orderby emp.Id descending
                            select emp).ToList();
                foreach (var item in data)
                {
                    employeeDTOs.Add(new EmployeeDTO
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Designation = item.Designation,
                        Salary = item.Salary
                    });
                }
                foreach (var item in employeeDTOs)
                {
                    Console.WriteLine($"Id : {item.Id} Name : {item.Name} Designation : {item.Designation} Salary : {item.Salary}");
                }
            }
        }
    }
}
