using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace parameterized_consructor
{
    class Employee
    {
        int Eid;
        string Ename;
        double Esal;
        public Employee()
        {
            Eid = 1;
            Ename = "Ramu";
            Esal = 1000000;
        }
        public Employee(int eid,string ename,double esal)
        {
            Eid = eid;
            Ename = ename;
            Esal = esal;
        }
        public void DisplayEmployeeDetails()
        {
            Console.WriteLine("Employee id is :" + Eid);
            Console.WriteLine("Employee name is :"+Ename);
            Console.WriteLine("Employee salary is :"+Esal);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("User defined default constructor values");
            Console.WriteLine("---------------------------------------");
            Employee emp = new Employee();
            emp.DisplayEmployeeDetails();
            Console.WriteLine("                                       ");
            Console.WriteLine("                                       ");
            Console.WriteLine("Parameterized constructor values");
            Console.WriteLine("--------------------------------");
            Employee e=new Employee(101,"Ravi",300000);
            e.DisplayEmployeeDetails();



        }
    }
}
