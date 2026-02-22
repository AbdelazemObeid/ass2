using System;
using System.Collections.Generic;
using System.Text;

namespace assinment1
{
    internal class fulltime : employee, mysalary
    {
        public int overtime;
        public fulltime(string name, int id, int salary, int overtime) : base(name, id, salary)
        {
            this.overtime = overtime;
        }
        public virtual double getsalary()
        {
            newsalary = (overtime + salary);
            return newsalary;
        }
        public override string ToString()
        {
            return base.ToString() + " , Overtime: " + overtime;
        }
    }
}
