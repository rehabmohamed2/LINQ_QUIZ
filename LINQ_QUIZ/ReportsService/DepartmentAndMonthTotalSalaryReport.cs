using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_QUIZ.ReportsService
{
    internal class DepartmentAndMonthTotalSalaryReport
    {
        public IEnumerable<DepartmentAndMonthTotalSalary> GenerateDepartmentAndMonthTotalSalaryReport()
        {
            var users = DataBase.UserSource.GetAllUsers();

            var result = users
                .Where(u => u.Department != null)
                .SelectMany(u => u.SalaryRecord.Select(s => new
                {
                    DepartmentName = u.Department.Name,
                    Month = (int)s.Month,
                    Amount = s.Amount
                }))
                .GroupBy(x => new { x.DepartmentName, x.Month })
                .Select(g => new DepartmentAndMonthTotalSalary
                {
                    DepartmentName = g.Key.DepartmentName,
                    Month = g.Key.Month,
                    TotalSalary = g.Sum(x => x.Amount)
                });

            return result;
        }
    }

    public class DepartmentAndMonthTotalSalary
    {
        public string DepartmentName { get; set; }
        public int Month { get; set; }
        public decimal TotalSalary { get; set; }
    }
}
