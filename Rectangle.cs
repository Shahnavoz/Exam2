using System;

namespace ExamTasks
{
    public class Rectangle
    {
        double Width;
        double Height;

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double GetArea()
        {
            return Width * Height;
        }
        public double GetPerimeter()
        {
            return 2 * (Width + Height) / 2;
        }

        public bool IsSquare()
        {
            if (Width == Height)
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