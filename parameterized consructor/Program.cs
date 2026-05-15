using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace parameterized_consructor
{
    class Student
    {
        int Sid;
        string Sname;
        int Sage;
        public Student()
        {
            Sid = 1;
            Sname = "Ramu";
            Sage = 18;
        }
        public Student(int sid,string sname,int sage)
        {
            Sid = sid;
            Sname = sname;
            Sage = sage;
        }
        public void DisplayStudentDetails()
        {
            Console.WriteLine("Student id is :" + Sid);
            Console.WriteLine("Student name is :"+Sname);
            Console.WriteLine("Student Age is :"+Sage);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("User defined default constructor values");
            Console.WriteLine("---------------------------------------");
            Student std = new Student();
            std.DisplayStudentDetails();
            Console.WriteLine("                                       ");
            Console.WriteLine("                                       ");
            Console.WriteLine("Parameterized constructor values");
            Console.WriteLine("--------------------------------");
            Student s=new Student(101,"Ravi",23);
            s.DisplayStudentDetails();



        }
    }
}
