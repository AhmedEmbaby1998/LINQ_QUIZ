using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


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
                new SalaryRecord(initialSalary,currentMonth)
            };
        }

        public void MakeAppraisal(decimal percentage)
        {
            if (SalaryRecord == null) return;
            var lastSalry = GetCurrentSalary();
            // task 4: check if there is more 2 appraisals in the current year
            var currentYear = DateTime.Now.Year;
            var appraisalsThisYear = SalaryRecord
                .Where(s => s.Year == currentYear)
                .Count();
            if (appraisalsThisYear > 2)
            {
                // throw exception
                throw new InvalidOperationException($"The employer's salary cannot have more than two appraisals this year");
            }
            var newSalaryAmount = lastSalry != null ? lastSalry + (lastSalry * percentage / 100) : 0;

            // task 3: MIN_WAGE < {salary} > Manager's salary
            const decimal MIN_WAGE = 2500;
            if (newSalaryAmount < MIN_WAGE)
            {
                // throw exception
                throw new InvalidOperationException($"The employer's salary cannot be less than the MIN_WAGE");
            }
            if (Manager != null)
            {
                var managerSalary = Manager.GetCurrentSalary();
                if (newSalaryAmount > managerSalary)
                {
                    // throw exception
                    throw new InvalidOperationException($"ALERT: the employer's salary is higher than his boss");
                }
            }
            var currentMonth = (Month)DateTime.Now.Month;
            var SalaryRecordsList = SalaryRecord.ToList();
            SalaryRecordsList.Add( new SalaryRecord(newSalaryAmount,currentMonth));
            SalaryRecord = SalaryRecordsList;

        }

        /// <summary>
        /// TODO: Get the last salary record of the user
        /// </summary>
        /// <returns></returns>
        public decimal GetCurrentSalary()
        {
            var currentsalary = SalaryRecord.OrderByDescending(s => s.Month).FirstOrDefault()?.Amount ?? 0;
            return currentsalary;
        }
    }
}
