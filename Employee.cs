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
        public DateTime birthDay;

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

        public double ReceiveWage(bool resetHours = true)
        {
            wage = numberOfHoursWorked + hourlyRate;

            Console.WriteLine($"{firstName} {lastName} je primio plaću u iznosu od {wage} eura za određeni broj sati: {numberOfHoursWorked}. ");

            if (resetHours)
            {
                numberOfHoursWorked = 0;
            }
            return wage;    
        }

        public void DisplayEmployeeDetails()
        {
            Console.WriteLine($"\nIme: \t{firstName}\nPrezime: \t{lastName}\nEmail: \t\t{email}\nDatum rođenja: \t{birthDay.ToShortDateString()}");
        }

        public Employee(string first, string last, string em, DateTime bd, double rate)
        {
            firstName = first;
            lastName = last;
            email = em;
            birthDay = bd;
            hourlyRate= rate;
            
        }

        public Employee(string first,string last,string em,DateTime bd) : this(first, last, em, bd, 0)
        {

        }

    }
}
