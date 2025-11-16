using LINQ_QUIZ.DataBase;
using LINQ_QUIZ.Models.Exceptions;
using LINQ_QUIZ.ReportsService;

namespace LINQ_QUIZ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-- Mr Embaby welcome to LINQ Quiz - HR Management System ===\n");

            Console.WriteLine("--- Department Report ---");
            var deptReport = new DepartmentReport();
            foreach (var dept in deptReport.GenerateReport())
            {
                Console.WriteLine($"Department: {dept.DepartmentName}");
                Console.WriteLine($"  Employees: {dept.EmployeeCount}");
                Console.WriteLine($"  Head: {dept.HeadOfDepartmentName}");
                Console.WriteLine($"  Total Salaries: {dept.TotalSalaries:C}");
                Console.WriteLine($"  Max Salary: {dept.MaxSalary:C}");
                Console.WriteLine($"  Min Salary: {dept.MinSalary:C}\n");
            }

            Console.WriteLine("--- Empty Departments ---");
            var emptyDepts = new EmptyDepartmentsReport();
            foreach (var dept in emptyDepts.GenerateEmptyDepartmentReport())
            {
                Console.WriteLine($"  {dept.Name}");
            }

            Console.WriteLine("\n--- Department & Month Total Salary ---");
            var deptMonthReport = new DepartmentAndMonthTotalSalaryReport();
            foreach (var item in deptMonthReport.GenerateDepartmentAndMonthTotalSalaryReport())
            {
                Console.WriteLine($"  {item.DepartmentName} - Month {item.Month}: {item.TotalSalary:C}");
            }

            Console.WriteLine("\n--- Total Salaries ---");
            var totalReport = new TotalSalariesReport();
            var total = totalReport.GenerateTotalSalariesReport();
            Console.WriteLine($"  Total Company Salaries: {total:C}");

            Console.WriteLine("\n--- Head of Each Department ---");
            var headReport = new HeadOfEachDepartmentReport();
            foreach (var item in headReport.GenerateHeadOfEachDepartmentReport())
            {
                Console.WriteLine($"  {item.department.Name}: {item.user.Name}");
            }

            Console.WriteLine("\n--- Testing Appraisal & Validation ---");
            var alice = UserSource.Alice;
            try
            {
                Console.WriteLine($"Alice current salary: {alice.GetCurrentSalary():C}");
                alice.MakeAppraisal(10);
                Console.WriteLine($"Alice after 10% appraisal: {alice.GetCurrentSalary():C}");
            }
            catch (InvalidSalaryException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
