using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LINQ_QUIZ.Models;
using LINQ_QUIZ.DataBase;

namespace LINQ_QUIZ.ReportsService
{
    internal class DepartmentReport
    {
        public IEnumerable<DepartmentReportResult> GenerateReport()
        {
            var users = DataBase.UserSource.GetAllUsers();

            // Implement the logic to generate the department report
            var departementReport = users
                .Where(u => u.Department != null)
                .GroupBy(u => u.Department)
                .Select(department_gp =>
                {
                    // get the head of the departement
                    var head = department_gp
                        .Where(u => u.Manager == null)
                        .OrderByDescending(u => u.GetCurrentSalary())
                        .FirstOrDefault();

                    return new DepartmentReportResult
                    {
                        DepartmentId = department_gp.Key.Id,
                        DepartmentName = department_gp.Key.Name,
                        EmployeeCount = department_gp.Count(),
                        HeadOfDepartmentName = head?.Name ?? "No Head Assigned",
                        TotalSalaries = department_gp.Sum(u => u.GetCurrentSalary()),
                        MaxSalary = department_gp.Max(u => u.GetCurrentSalary()),
                        MinSalary = department_gp.Min(u => u.GetCurrentSalary())
                    };
                })
                .OrderBy(r => r.DepartmentName);
            return departementReport;

        }
    }

    public class DepartmentReportResult
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int EmployeeCount { get; set; }
        public string? HeadOfDepartmentName { get; set; }
        public decimal TotalSalaries { get; set; }
        public decimal MaxSalary { get; set; }
        public decimal MinSalary { set; get; }

    }
}
