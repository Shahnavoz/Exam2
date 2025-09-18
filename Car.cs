using System;

namespace ExamTasks
{
    public class Car
    {
        string _brand;
        int _year;
        double Speed;

        public Car(string brand, int year, double speed)
        {
            _brand = brand;
            _year = year;
            Speed = speed;
        }

        public void ShowInfo()
        {
            System.Console.WriteLine($"Marka:{_brand},Year:{_year},Probeg:{Speed}");
        }
        public bool Isold()
        {
            if ((DateTime.Now.Year-_year)>10)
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