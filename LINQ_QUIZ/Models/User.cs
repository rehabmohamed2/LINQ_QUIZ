using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LINQ_QUIZ.Models.Enums;
using LINQ_QUIZ.Models.Exceptions;

namespace LINQ_QUIZ.Models
{
    internal class User
    {
        public int Id { get;private set; }
        public string Name { get;private set; }
        public int Age { get;private set; }
        public string Country { get;private set; }
        public Department? Department { get;private set; }
        public User? Manager { get;private set; }
        public IEnumerable<SalaryRecord> SalaryRecord { get;private set; }

        public User(int id, string name, int age, string country,User? manager,Department? department,decimal initialSalary)
        {
            Id = id;
            Name = name;
            Age = age;
            Country = country;
            Department = department;
            Manager = manager;
            var currentMonth = (Month)DateTime.Now.Month;
            SalaryRecord = new List<SalaryRecord>
            {
                new SalaryRecord(initialSalary, currentMonth)
            };
        }

        public void MakeAppraisal(decimal percentage)
        {
            if (SalaryRecord == null) return;

            var currentYear = DateTime.Now.Year;
            var appraisalsThisYear = SalaryRecord.Count(s => (int)s.Month >= 1 && (int)s.Month <= 12);

            if (appraisalsThisYear >= 2)
            {
                throw new InvalidSalaryException("Cannot give more than 2 appraisals in a year");
            }

            var currentSalary = GetCurrentSalary();
            var newSalary = currentSalary + (currentSalary * percentage / 100);

            if (newSalary < 2500)
            {
                throw new InvalidSalaryException("Salary cannot be less than minimum wage of 2500");
            }

            if (Manager != null)
            {
                var managerSalary = Manager.GetCurrentSalary();
                if (newSalary > managerSalary)
                {
                    throw new InvalidSalaryException("Employee salary cannot exceed manager salary");
                }
            }

            var currentMonth = (Month)DateTime.Now.Month;
            var records = SalaryRecord.ToList();
            records.Add(new SalaryRecord(newSalary, currentMonth));
            SalaryRecord = records;
        }

        public decimal GetCurrentSalary()
        {
            return SalaryRecord.OrderByDescending(s => s.Month).FirstOrDefault()?.Amount ?? 0;
        }
    }
}
