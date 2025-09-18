using System;

namespace ExamTasks
{
    public class Student
    {
        string Name;
        int Age = 18;

        public Student(string name)
        {
            Name = name;

        }
        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public bool IsAdult()
        {
            if (Age >= 18)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}