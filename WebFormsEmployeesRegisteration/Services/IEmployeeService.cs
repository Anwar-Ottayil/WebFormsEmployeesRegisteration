using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebFormsEmployeesRegisteration.Models;

namespace WebFormsEmployeesRegisteration.Services
{
    public interface IEmployeeService
    {
        Employee Add(Employee emp);
        List<Employee> GetAll();
        List<Employee> Search(string email, string phone, string qualification);
        Employee GetById(int id);
        void Delete(int id);
        void Update(Employee emp);
    }
}
