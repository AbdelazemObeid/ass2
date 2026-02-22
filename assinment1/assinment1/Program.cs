using System;
using assinment1;

namespace Assignment1
{
    class Program
    {
        public static void Main(string[] args)
        {
            List<employee> reports = new List<employee>();
            parttime p1 = new parttime("Omar", 3, 20, 100 , 200);
            parttime p2 = new parttime("Ali", 2, 40, 120 , 100);
            parttime p3 = new parttime("Sara", 4, 30, 150 , 150);
            parttime p4 = new parttime("Ahmed", 1, 25, 80 , 250);
            parttime p5 = new parttime("Hassan", 5, 15, 50 , 300);
            fulltime f1 = new fulltime("Omar", 3, 6000 ,20);
            fulltime f2 = new fulltime("Ali", 2, 7000 ,30);
            fulltime f3 = new fulltime("Sara", 4, 8000 ,40);
            fulltime f4 = new fulltime("Ahmed", 1, 9000 ,50);
            fulltime f5 = new fulltime("Hassan", 5, 10000 ,60);
            manager m1 = new manager("Omar", 3, 7000, 2000, 3000);
            hr h1 = new hr("Ali", 2, 5000, 1000);
            //h1.createreport(p1);
            print(h1);
            print(m1);
            print(p1);
            print(p2);
            print(p3);
            print(p4);
            print(p5);
            print(f1);
            print(f2);
            print(f3);
            print(f4);
            print(f5);
            m1.createreport(p1 , reports);
            m1.createreport(p2 , reports);
            h1.createreport(f3 , reports);
            h1.createreport(f4 , reports);
            Console.WriteLine("Reports :");
            foreach (employee e in reports)
            {
                Console.WriteLine(e);
            }
        }
        public static void print(mysalary salary)
        {
            salary.getsalary();
            Console.WriteLine(salary.ToString());
        }
    }
}
