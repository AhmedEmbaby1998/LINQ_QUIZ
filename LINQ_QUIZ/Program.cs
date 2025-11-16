using System;
using System.Collections.Generic;
using System.Linq;
using LINQ_QUIZ.ReportsService;
using LINQ_QUIZ.DataBase;

namespace LINQ_QUIZ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("================tasnim=================");
            Console.WriteLine("REPORTS");
            Console.WriteLine("=================================\n");

            TestTotalSalariesReport();

            TestDepartmentReport();

            TestEmptyDepartmentsReport();

            TestHeadOfEachDepartmentReport();

            TestDepartmentAndMonthReport();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static void TestTotalSalariesReport()
        {
            Console.WriteLine("TOTAL_SALARIES REPORT");
            var report = new TotalSalariesReport();
            var total = report.GenerateTotalSalariesReport();
            Console.WriteLine($"Total Company Salaries: ${total:N2}");
            Console.WriteLine();
        }

        static void TestDepartmentReport()
        {
            Console.WriteLine("DEPARTMENT_INFO REPORT");
            var report = new DepartmentReport();
            var results = report.GenerateReport();

            foreach (var dept in results)
            {
                Console.WriteLine($"Department: {dept.DepartmentName} (ID: {dept.DepartmentId})");
                Console.WriteLine($"Head: {dept.HeadOfDepartmentName}");
                Console.WriteLine($"Employees: {dept.EmployeeCount}");
                Console.WriteLine($"Total Salaries: ${dept.TotalSalaries:N2}");
                Console.WriteLine($"Salary Range: ${dept.MinSalary:N2} - ${dept.MaxSalary:N2}");
                Console.WriteLine();
            }
        }

        static void TestEmptyDepartmentsReport()
        {
            Console.WriteLine("EMPTY DEPARTMENTS REPORT");
            var report = new EmptyDepartmentsReport();
            var results = report.GenerateEmptyDepartmentReport();

            if (results.Any())
            {
                Console.WriteLine("Empty Departments:");
                foreach (var dept in results)
                {
                    Console.WriteLine($"  - {dept.Name} (ID: {dept.Id})");
                }
            }
            else
            {
                Console.WriteLine("No empty departments found.");
            }
            Console.WriteLine();
        }

        static void TestHeadOfEachDepartmentReport()
        {
            Console.WriteLine("HEAD OF EACH DEPARTMENT REPORT");
            var report = new HeadOfEachDepartmentReport();
            var results = report.GenerateHeadOfEachDepartmentReport();

            foreach (var (department, user) in results)
            {
                Console.WriteLine($"{department.Name}: {user.Name} (${user.GetCurrentSalary():N2})");
            }
            Console.WriteLine();
        }

        static void TestDepartmentAndMonthReport()
        {
            Console.WriteLine("DEPARTMENT WITH MONTH SALARY REPORT");
            var report = new DepartmentAndMonthTotalSalaryReport();
            var results = report.GenerateDepartmentAndMonthTotalSalaryReport();

            foreach (var item in results)
            {
                Console.WriteLine($"{item.DepartmentName} - {item.Month}: ${item.TotalSalary:N2}");
            }
            Console.WriteLine();
        }
    }
}