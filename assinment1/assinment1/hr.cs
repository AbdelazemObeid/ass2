using System;
using System.Collections.Generic;
using System.Text;

namespace assinment1
{
    internal class hr : fulltime, Ireportable, mysalary
    {
        public hr(string name, int id, int salary, int overtime) : base(name, id, salary, overtime)
        {
        }
        public void createreport(employee e, List<employee> l)
        {
            l.Add(e);
            Console.WriteLine(e.name + " has reported");
        }
        public override double getsalary()
        {
            newsalary = (overtime + salary);
            return newsalary;
        }
        public override string ToString()
        {
            return base.ToString() + " , HR";
        }
    }
}
