using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_QUIZ.Models
{
    internal class SalaryRecord
    {
        public decimal Amount { get; private set; }
        public Month Month { get; private set; }
        public int Year { get; private set; }

        public SalaryRecord(decimal amount, Month month, int year)
        {
            Amount = amount;
            Month = month;
            Year = year;
        }

        // overloaded to adabt to current year
        public SalaryRecord(decimal amount, Month month)
            : this(amount, month, DateTime.Now.Year)
        {
        }
    }
}