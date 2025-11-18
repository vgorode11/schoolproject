using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace SchoolProject
{
    class School
    {
        public string Name { get; private set; }
        private List<Student> listStudents;

        public School(string name)
        {
            Name = name;
            listStudents = new List<Student>();
        }

        public void Add(Student s)
        {
            listStudents.Add(s);
        }

        public override string ToString()
        {
            string result = $"Ученики школы {Name}:\n";
            for (int i = 0; i < listStudents.Count; i++)
            {
                result += $"{i + 1}. {listStudents[i]}\n";
            }
            return result;
        }
    }
}
