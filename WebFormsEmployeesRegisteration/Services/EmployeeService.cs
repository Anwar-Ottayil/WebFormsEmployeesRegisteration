using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WebFormsEmployeesRegisteration.Data;
using WebFormsEmployeesRegisteration.Models;

namespace WebFormsEmployeesRegisteration.Services
{
    public class EmployeeService : IEmployeeService, IDisposable
    {
        private readonly EmployeeDbContext _ctx;

        public EmployeeService()
        {
            _ctx = new EmployeeDbContext();
        }

        public Employee Add(Employee emp)
        {
            var added = _ctx.Employees.Add(emp);
            _ctx.SaveChanges();
            return added;
        }

        public List<Employee> GetAll()
        {
            return _ctx.Employees.OrderByDescending(e => e.CreatedAt).ToList();
        }

        public List<Employee> Search(string email, string phone, string qualification)
        {
            var q = _ctx.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(email))
            {
                var eTrim = email.Trim();
                q = q.Where(x => x.Email.Contains(eTrim));
            }

            if (!string.IsNullOrWhiteSpace(phone))
            {
                var pTrim = phone.Trim();
                q = q.Where(x => x.Phone.Contains(pTrim));
            }

            if (!string.IsNullOrWhiteSpace(qualification) && qualification != "All")
            {
                q = q.Where(x => x.Qualification == qualification);
            }

            return q.OrderByDescending(x => x.CreatedAt).ToList();
        }

        public Employee GetById(int id)
        {
            return _ctx.Employees.Find(id);
        }

        public void Delete(int id)
        {
            var e = _ctx.Employees.Find(id);
            if (e != null)
            {
                _ctx.Employees.Remove(e);
                _ctx.SaveChanges();
            }
        }

        public void Update(Employee emp)
        {
            _ctx.Entry(emp).State = EntityState.Modified;
            _ctx.SaveChanges();
        }

        public void Dispose()
        {
            _ctx?.Dispose();
        }
    }
}