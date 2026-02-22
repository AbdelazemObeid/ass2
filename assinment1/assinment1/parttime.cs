using System;
using System.Collections.Generic;
using System.Text;

namespace assinment1
{
    internal class parttime : employee, mysalary
    {
        public int hours;
        public int hourrate;
        public parttime(string name, int id, int salary, int hours, int hourrate) : base(name, id, salary)
        {
            this.hours = hours;
            this.hourrate = hourrate;
        }
        public double getsalary()
        {
            newsalary = (hours * hourrate);
            return newsalary;
        }
        public override string ToString()
        {
            return base.ToString() + " , Hours: " + hours + " , Hour Rate: " + hourrate;
        }
    }
}
