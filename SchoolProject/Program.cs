using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject
{
    class Program
    {
        static void Main()
        {
            School mySchool = new School("Детская академия");
            Student s1 = new Student(); 
            Student s2 = new Student(); 
            Student s3 = new Student("Ivan", 3, 4.5);

            mySchool.Add(s1);
            mySchool.Add(s2);
            mySchool.Add(s3);

            Console.WriteLine(mySchool.ToString());

            s1.Pass();
            s3.Pass();
            s3.Pass(); 

            Console.WriteLine("Обновленный список:");
            Console.WriteLine(mySchool.ToString());
        }
    }
}

