using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LINQ_QUIZ.Models;
using LINQ_QUIZ.DataBase;



namespace LINQ_QUIZ.ReportsService
{
    internal class DepartmentAndMonthTotalSalaryReport
    {
        public IEnumerable<DepartmentAndMonthTotalSalary> GenerateDepartmentAndMonthTotalSalaryReport()
        {
            var users = DataBase.UserSource.GetAllUsers();
            // Implement the logic to generate the department and month total salary report
            var monthlySalariesReport = users
                .Where(u => u.Department != null) // note :::: better check if null fires with salaries
                .SelectMany(u => u.SalaryRecord.Select(s_r => new
                {
                    DepartmentName = u.Department.Name,
                    Month = s_r.Month,
                    Amount = s_r.Amount
                }))
                .GroupBy(x => new { x.DepartmentName, x.Month })
                .Select(t => new DepartmentAndMonthTotalSalary
                {
                    DepartmentName = t.Key.DepartmentName,
                    Month = t.Key.Month,
                    TotalSalary = t.Sum(x => x.Amount)
                })
                .OrderBy(departement => departement.DepartmentName)
                .ThenBy(departement => departement.Month);

            return monthlySalariesReport;
        }
    }

    public class DepartmentAndMonthTotalSalary
    {
        public string DepartmentName { get; set; }
        public Month Month { get; set; }
        public decimal TotalSalary { get; set; }
    }
}
