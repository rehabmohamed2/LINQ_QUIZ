using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LINQ_QUIZ.DataBase;
using LINQ_QUIZ.Models;

namespace LINQ_QUIZ.ReportsService
{
    internal class EmptyDepartmentsReport
    {
        public IEnumerable<Department> GenerateEmptyDepartmentReport()
        {
            IEnumerable<User> users = UserSource.GetAllUsers();

            var allDepartments = new List<Department>
            {
                Department.IT,
                Department.SERVICE_GROUP,
                Department.HR,
                Department.OIL_AND_GAS
            };

            var occupiedDepartments = users
                .Where(u => u.Department != null)
                .Select(u => u.Department)
                .Distinct();

            var emptyDepartments = allDepartments
                .Where(d => !occupiedDepartments.Contains(d));

            return emptyDepartments;
        }
    }
}
