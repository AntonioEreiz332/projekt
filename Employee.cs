using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projekt
{
    internal class Employee
    {
        public string firstName;
        public string lastName; 
        public string email;

        public int numberOfHoursWorked;
        public double wage;
        public double hourlyRate;

        const int minimalHoursWorkedUnit = 1;


        public void PerformWork()
        {
            PerformWork(minimalHoursWorkedUnit);
        }


        public void PerformWork(int numberOfHours)
        {
            numberOfHoursWorked += numberOfHours;

            Console.WriteLine($"{firstName} {lastName} je radio/la {numberOfHours} sati! ");

        }

    }
}
