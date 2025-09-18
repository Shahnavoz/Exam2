using System;

namespace ExamTasks
{
    public record PersonRecord
    {
        string Name;
        public int Age;

        public PersonRecord(string name, int age)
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