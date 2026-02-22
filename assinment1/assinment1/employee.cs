using System;
using System.Collections.Generic;
using System.Text;

namespace assinment1
{
    internal abstract class employee
    {
        public string name;
        public int id;
        public int salary;
        public int newsalary;
        public employee(string name, int id, int salary)
        {
            this.name = name;
            this.id = id;
            this.salary = salary;
        }
        public override string ToString()
        {
            return "Name: " + name + " , ID: " + id + " , Salary: " + newsalary ;
        }
    }
}
