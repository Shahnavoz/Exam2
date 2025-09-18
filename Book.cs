using System;

namespace ExamTasks
{
    public class Book
    {
        string BookName;
        string Author;
        int Year;

        public Book(string bookName, string author, int year)
        {
            BookName = bookName;
            Author = author;
            Year = year;

            System.Console.WriteLine($"Nazvaniye: {BookName},Author: {Author},Year: {Year}");
        }

        // public void ToString()
        // {
            
        // }


        public bool IsClassic()
        {
            if ((DateTime.Now.Year - Year) > 50)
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