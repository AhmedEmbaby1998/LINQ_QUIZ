using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LINQ_QUIZ.DataBase;
using LINQ_QUIZ.Models;

namespace LINQ_QUIZ.ReportsService
{
    internal class HeadOfEachDepartmentReport
    {
        public IEnumerable<(Department department,User user)> GenerateHeadOfEachDepartmentReport()
        {
            IEnumerable<User> users = UserSource.GetAllUsers();
            // Implement the logic to get the head of each department
            var headOfDepartment = users
                .Where(u => u.Department != null &&
                    users.Any(sub => sub.Manager == u &&
                        sub.Department == u.Department))
                .Select(u => (department: u.Department!, user: u));

            return headOfDepartment;

        }
    }
}
