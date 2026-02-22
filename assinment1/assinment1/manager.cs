using System;
using System.Collections.Generic;
using System.Text;

namespace assinment1
{
    internal class manager : fulltime, Ireportable, mysalary
    {
        public int bonus;
        public manager(string name, int id, int salary, int overtime, int bonus) : base(name, id, salary, overtime)
        {
            this.bonus = bonus;
        }
        public void createreport(employee e, List<employee> l)
        {
            l.Add(e);
            Console.WriteLine(e.name + " has reported");
        }
        public override double getsalary()
        {
            newsalary = (overtime + salary + bonus);
            return newsalary;
        }
        public override string ToString()
        {
            return base.ToString() + " , Bonus: " + bonus;
        }
    }
}
