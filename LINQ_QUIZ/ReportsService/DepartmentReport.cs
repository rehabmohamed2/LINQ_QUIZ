using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_QUIZ.ReportsService
{
    internal class DepartmentReport
    {
        public IEnumerable<DepartmentReportResult> GenerateReport()
        {
            var users = DataBase.UserSource.GetAllUsers();

            var result = users
                .Where(u => u.Department != null)
                .GroupBy(u => u.Department)
                .Select(g => new DepartmentReportResult
                {
                    DepartmentId = g.Key.Id,
                    DepartmentName = g.Key.Name,
                    EmployeeCount = g.Count(),
                    HeadOfDepartmentName = g.FirstOrDefault(u => u.Manager == null)?.Name ?? "not assigned",
                    TotalSalaries = g.Sum(u => u.GetCurrentSalary()),
                    MaxSalary = g.Max(u => u.GetCurrentSalary()),
                    MinSalary = g.Min(u => u.GetCurrentSalary())
                });

            return result;
        }
    }

    public class DepartmentReportResult
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int EmployeeCount { get; set; }
        public string HeadOfDepartmentName { get; set; }
        public decimal TotalSalaries { get; set; }
        public decimal MaxSalary { get; set; }
        public decimal MinSalary { set; get; }

    }
}
